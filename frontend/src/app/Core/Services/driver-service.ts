import { HttpClient } from "@angular/common/http";
import { Service, inject } from "@angular/core";
import { Observable } from "rxjs";
import { MyTrip } from "../../Models/trip-dto";
import { api } from "../api";
@Service()
export class DriverService {
  private http = inject(HttpClient);
  myTrips(): Observable<MyTrip[]> {
    return this.http.get<MyTrip[]>(api("driver/trips"));
  }
  start(tripId: number): Observable<unknown> {
    return this.http.post(api(`driver/trips/${tripId}/start`), {});
  }
  proof(
    tripId: number,
    stopId: number,
    receiverName: string,
    photo: File,
  ): Observable<{
    tripStatus: string;
  }> {
    const data = new FormData();
    data.append("receiverName", receiverName);
    data.append("photo", photo);
    return this.http.post<{ tripStatus: string }>(
      api(`driver/trips/${tripId}/stops/${stopId}/proof`),
      data,
    );
  }
  ping(
    tripId: number,
    latitude: number,
    longitude: number,
    speedKmh: number,
  ): Observable<unknown> {
    return this.http.post(api(`driver/trips/${tripId}/pings`), {
      latitude,
      longitude,
      speedKmh,
    });
  }
}
