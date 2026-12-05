import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ITournament, surfaceLabels, tournamentLevelLabels } from './tournament';
import { SortColumn, SortState } from './tournament-list.types';

@Component({
  imports: [RouterLink],
  selector: 'ac-tournament-table',
  templateUrl: './tournament-table.component.html',
})
export class TournamentTableComponent {
  readonly tournaments = input.required<readonly ITournament[]>();
  readonly isLoading = input.required<boolean>();
  readonly showInactive = input.required<boolean>();
  readonly sort = input.required<SortState>();

  readonly sortRequested = output<SortColumn>();
  readonly activeChange = output<{ tournament: ITournament; input: HTMLInputElement }>();

  readonly tournamentLevelLabels = tournamentLevelLabels;
  readonly surfaceLabels = surfaceLabels;
}
