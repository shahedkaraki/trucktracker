import { Component, computed, inject } from "@angular/core";
import { toSignal } from "@angular/core/rxjs-interop";
import { catchError, of } from "rxjs";
import { AuthService } from "../../../Core/Services/auth-service";
import { DriverService } from "../../../Core/Services/driver-service";
import { MyTrip } from "../../../Models/trip-dto";
import { DatePipe } from "@angular/common";
import { DayTimePipe } from "../day-time-pipe";
import { RouterLink } from "@angular/router";
import { Icon } from "../../../Shared/Components/icon/icon";
import { StatusBadge } from "../../../Shared/Components/status-badge/status-badge";

@Component({
  imports: [DatePipe, DayTimePipe, RouterLink, Icon, StatusBadge],
  selector: "app-driver-trips",
  styleUrl: "./driver-trips.css",
  templateUrl: "./driver-trips.html",
})
export class DriverTrips {
  private result = toSignal(
    inject(DriverService)
      .myTrips()
      .pipe(catchError(() => of(undefined))),
  );
  private trips = computed(() => this.result() ?? []);
  readonly loaded = computed(() => this.result() !== undefined);
  private firstName =
    inject(AuthService).session()?.fullName.split(" ")[0] ?? "";
    
  readonly greeting = (() => {
    const hour = new Date().getHours();
    return `${hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening"},
${this.firstName}`;
  })();
  readonly active = computed(
    () =>
      this.trips().find((t) => t.status === "InTransit") ??
      this.trips().find((t) => t.status === "Dispatched"),
  );
  readonly nextStop = computed(() =>
    this.active()?.stops.find(
      (s) => s.zoneType === "Delivery" && !s.hasProofOfDelivery,
    ),
  );
  readonly groups = computed(() => [
    {
      title: "Upcoming",
      empty: "Nothing scheduled.",
      trips: this.trips()
        .filter((t) => t.status === "Planned")
        .sort((a, b) => a.plannedStart.localeCompare(b.plannedStart)),
    },
    {
      title: "Recent",
      empty: "",
      trips: this.trips()
        .filter((t) =>
          ["Delivered", "Completed", "Cancelled"].includes(t.status),
        )
        .sort((a, b) => b.plannedStart.localeCompare(a.plannedStart))
        .slice(0, 5),
    },
  ]);
  route(trip: MyTrip): string {
    return trip.stops.map((s) => s.zoneName.split(" · ")[0]).join(" → ");
  }
}
