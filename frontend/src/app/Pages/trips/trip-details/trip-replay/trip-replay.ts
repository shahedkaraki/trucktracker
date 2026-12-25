import { Component, input } from '@angular/core';

@Component({
  selector: 'app-trip-replay',
  templateUrl: './trip-replay.html',
  styleUrl: './trip-replay.css',
})
export class TripReplayPlayer {
  readonly tripId = input.required<number>();
}
