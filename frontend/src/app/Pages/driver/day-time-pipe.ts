import { formatDate } from "@angular/common";
import { Pipe, PipeTransform } from "@angular/core";

@Pipe({
  name: "dayTime",
})
export class DayTimePipe implements PipeTransform {
  transform(value: string | null): string {
    if (!value) return "—";
    const date = new Date(value);
    const days = Math.round(
      (new Date(value).setHours(0, 0, 0, 0) - new Date().setHours(0, 0, 0, 0)) /
        86400000,
    );
    const day =
      days === 0
        ? "Today"
        : days === 1
          ? "Tomorrow"
          : days === -1
            ? "Yesterday"
            : formatDate(date, "dd MMM", "en-US");
    return `${day}, ${formatDate(date, "HH:mm", "en-US")}`;
  }
}
