using TruckTracker.Core.DTOs.DriverTrips;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;
using TruckTracker.Core.Storage;

namespace TruckTracker.Infrastructure.Services
{
    public class DriverTripService (IDriverTripRepository trips, IImageService image) : IDriverTripService
    {
        //search for a driver through id in the repository
        public Task<List<MyTripDto>> GetMyTripsAsync(int driverId) =>
            trips.GetForDriverAsync(driverId);

        //start a trip for a driver
        public async Task StartTripAsync(int tripId, int driverId)
        {
            var trip = await trips.GetWithTruckAsync(tripId)
                ?? throw new NotFoundException($"Trip with id {tripId} not found.");

            //check if the trip is assigned to the driver
            if(trip.DriverId != driverId)
                throw new ForbiddenException($"Trip with id {tripId} is not assigned to you.");
            //check if the trip is in planned status
            if(trip.Status != TripStatus.Dispatched)
                throw new BadRequestException($"Only a Dispatched trip can be started. This trip is {trip.Status}.");
            trip.Status = TripStatus.InTransit;
            trip.StartedAt = DateTime.UtcNow;

            //Notice that we checked all the rules and now to update the truck status to on trip.
            if (trip.Truck != null)
                trip.Truck.Status = TruckStatus.OnTrip;

            await trips.UpdateAsync(trip);

        }

        // FR-20: Records proof of delivery for a trip stop.
        public async Task<ProofResultDto> RecordProofAsync(int tripId, int stopId, int driverId,
string receiverName, Stream photo, string fileName, long length)
        {
            var trip = await trips.GetWithStopsAsync(tripId) 
                ?? throw new NotFoundException($"Trip {tripId} was not found.");
         if (trip.DriverId != driverId) 
                throw new ForbiddenException("This trip is not assigned to you.");
            if (trip.Status != TripStatus.InTransit)
                throw new BadRequestException("A proof of delivery is recorded only while the trip is In Transit.");
            var stop = trip.Stops.FirstOrDefault(s => s.Id == stopId)
        ??
throw new NotFoundException($"Stop {stopId} is not part of this trip.");
            if (stop.Zone.Type != ZoneType.Delivery)
                throw new BadRequestException("A proof of delivery is only for Delivery stops.");
            if (stop.PodPhotoUrl is not null)
                throw new ConflictException("This stop already has a proof of delivery.");
            if (string.IsNullOrWhiteSpace(receiverName) || receiverName.Length > 100)
                throw new BadRequestException("The receiver name is required (up to 100 characters).");
            stop.ReceiverName = receiverName.Trim();

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                ".pdf" => throw new BadRequestException("PDF files are not allowed for proof of delivery. Please upload an image (.jpg, .jpeg, .png, or .webp)."),
                _ => throw new BadRequestException("Unsupported image format.")
            };

            stop.PodPhotoUrl = await image.SaveImageAsync(photo, fileName, length, "pod");

            var allDone = trip.Stops.Where(s => s.Zone.Type == ZoneType.Delivery).All(s => s.PodPhotoUrl != null);
            if (allDone)
            {
                trip.Status = TripStatus.Delivered;
                // section 5.1
                trip.DeliveredAt = DateTime.UtcNow;
                // Later: notify dispatchers and email the customer
            }
            await trips.UpdateAsync(trip);
            return new ProofResultDto(stop.Id, stop.ReceiverName, stop.PodPhotoUrl, trip.Status.ToString());
        }



    }
}
