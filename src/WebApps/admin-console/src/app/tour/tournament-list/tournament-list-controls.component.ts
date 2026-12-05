import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Surface, TournamentLevel, surfaceLabels, tournamentLevelLabels } from './tournament';
import { EventKey } from './tournament-list.types';

@Component({
  imports: [RouterLink],
  selector: 'ac-tournament-list-controls',
  templateUrl: './tournament-list-controls.component.html',
})
export class TournamentListControlsComponent {
  readonly searchTerm = input.required<string>();
  readonly showInactive = input.required<boolean>();
  readonly filterEnabled = input.required<boolean>();
  readonly levelFilter = input.required<string>();
  readonly surfaceFilter = input.required<string>();
  readonly selectedEvents = input.required<ReadonlySet<EventKey>>();
  readonly levelOptions = input.required<readonly TournamentLevel[]>();
  readonly surfaceOptions = input.required<readonly Surface[]>();

  readonly searchTermChange = output<string>();
  readonly searchRequested = output<void>();
  readonly filterToggle = output<void>();
  readonly showInactiveChange = output<boolean>();
  readonly levelFilterChange = output<string>();
  readonly surfaceFilterChange = output<string>();
  readonly eventToggle = output<{ key: EventKey; selected: boolean }>();

  readonly tournamentLevelLabels = tournamentLevelLabels;
  readonly surfaceLabels = surfaceLabels;
  readonly eventOptions: readonly { key: EventKey; label: string }[] = [
    { key: 'mensSingles', label: "Men's Singles" },
    { key: 'womensSingles', label: "Women's Singles" },
    { key: 'mensDoubles', label: "Men's Doubles" },
    { key: 'womensDoubles', label: "Women's Doubles" },
    { key: 'mixedDoubles', label: 'Mixed Doubles' },
  ];
}
