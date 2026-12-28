import {
  Component,
  OnChanges,
  OnDestroy,
  OnInit,
  computed,
  inject,
  input,
  signal,
} from "@angular/core";
import { DatePipe } from "@angular/common";
import { apiErrors } from "../../../Core/api";
import { DriverService } from "../../../Core/Services/driver-service";
import { ToastService } from "../../../Core/Services/toast-service";
import { MyTrip, MyTripStop } from "../../../Models/trip-dto";
import { Icon } from "../../../Shared/Components/icon/icon";
import {
  STATUS,
  StatusBadge,
} from "../../../Shared/Components/status-badge/status-badge";
import { DayTimePipe } from "../day-time-pipe";
@Component({
  selector: "app-driver-trip",
  imports: [DatePipe, DayTimePipe, Icon, StatusBadge],
  templateUrl: "./driver-trip.html",
  styleUrl: "./driver-trip.css",
  host: { "(document:keydown.escape)": "closeSheets()" },
})
export class DriverTrip implements OnChanges, OnDestroy {
  private service = inject(DriverService);
  private toast = inject(ToastService);
  private watchId: number | null = null;
  private lastSent = 0;
  readonly statuses = STATUS;
  readonly id = input.required<string>();
  readonly trip = signal<MyTrip | null>(null);
  readonly speed = signal<number | null>(null);
  readonly confirmStart = signal(false);
  readonly proofStop = signal<MyTripStop | null>(null);
  readonly receiver = signal("");
  readonly photo = signal<File | null>(null);
  readonly preview = signal("");
  readonly busy = signal(false);
  readonly inTransit = computed(() => this.trip()?.status === "InTransit");
  readonly nextStopId = computed(
    () =>
      this.trip()?.stops.find(
        (s) => s.zoneType === "Delivery" && !s.hasProofOfDelivery,
      )?.stopId,
  );
  ngOnChanges(): void {
    this.stopSharing();
    this.closeSheets();
    this.trip.set(null);
    this.speed.set(null);
    this.load();
  }
  ngOnDestroy(): void {
    this.stopSharing();
    this.setPhoto(null);
    
  }
  isDone(stop: MyTripStop): boolean {
    return stop.zoneType === "Delivery"
      ? stop.hasProofOfDelivery
      : !!stop.arrivedAt;
  }
  mapUrl(stop: MyTripStop): string {
    const { latitude: lat, longitude: lng } = stop;
    return `https://www.openstreetmap.org/?mlat=${lat}&mlon=${lng}#map=16/${lat}/${lng}`;
  }
  start(): void {
    if (this.busy()) return;
    this.busy.set(true);
    this.service.start(Number(this.id())).subscribe({
      next: () => {
        this.busy.set(false);
        this.confirmStart.set(false);
        this.toast.show("Trip started", "Customer emailed the tracking link.");
        this.load();
      },
      error: (e) => {
        this.busy.set(false);
        this.confirmStart.set(false);
        this.toast.show("Cannot start", apiErrors(e)[0], "err");
      },
    });
  }
  openProof(stop: MyTripStop): void {
    this.receiver.set("");
    this.setPhoto(null);
    this.proofStop.set(stop);
  }
  closeSheets(): void {
    this.confirmStart.set(false);
    this.proofStop.set(null);
    this.setPhoto(null);
  }
  pickPhoto(input: HTMLInputElement): void {
    const file = input.files?.[0];
    if (!file) return;
    if (
      !/\.(jpe?g|png|webp)$/i.test(file.name) ||
      file.size > 2 * 1024 * 1024
    ) {
      return this.toast.show(
        "Photo not accepted",
        "Use a JPG, PNG or WEBP image up to 2 MB.",
        "err",
      );
    }
    this.setPhoto(file);
  }
  sendProof(): void {
    const stop = this.proofStop();
    const photo = this.photo();
    const name = this.receiver().trim();
    if (this.busy() || !stop || !photo || !name) return;
    this.busy.set(true);
    this.service.proof(Number(this.id()), stop.stopId, name, photo).subscribe({
      next: (result) => {
        this.busy.set(false);
        this.closeSheets();
        if (result.tripStatus === "Delivered")
          this.toast.show(
            "Trip delivered",
            "Dispatcher notified and customer emailed.",
          );
        else this.toast.show("Proof of delivery saved", `Received by ${name}`);
        this.load();
      },
      error: (e) => {
        this.busy.set(false);
        this.toast.show("Not saved", apiErrors(e)[0], "err");
      },
    });
  }
  private setPhoto(file: File | null): void {
    if (this.preview()) URL.revokeObjectURL(this.preview());
    this.photo.set(file);
    this.preview.set(file ? URL.createObjectURL(file) : "");
  }
  private load(): void {
    this.service.myTrips().subscribe((list) => {
      this.trip.set(list.find((t) => t.id === Number(this.id())) ?? null);
      if (this.inTransit()) this.share();
      else this.stopSharing();
    });
  }
  private share(): void {
    if (this.watchId !== null || !navigator.geolocation) return;
    this.watchId = navigator.geolocation.watchPosition(
      (position) => {
        if (Date.now() - this.lastSent < 2000) return;
        this.lastSent = Date.now();
        const kmh = Math.max(0, Math.round((position.coords.speed ?? 0) * 3.6));
        this.speed.set(kmh);
        this.service
          .ping(
            Number(this.id()),
            position.coords.latitude,
            position.coords.longitude,
            kmh,
          )
          .subscribe({ error: () => {} });
      },
      () =>
        this.toast.show(
          "Location is off",
          "Allow location to share your position.",
          "warn",
        ),
      { enableHighAccuracy: true },
    );
  }
  private stopSharing(): void {
    if (this.watchId !== null) navigator.geolocation.clearWatch(this.watchId);
    this.watchId = null;
  }
}
