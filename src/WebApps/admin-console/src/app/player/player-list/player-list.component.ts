import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { catchError, finalize, forkJoin, of } from 'rxjs';
import { Player } from '../player';
import { PlayerService } from '../playerService';

const EMPTY_PLAYER_RESULTS = {
  malePlayers: [] as readonly Player[],
  femalePlayers: [] as readonly Player[],
};

@Component({
  imports: [],
  selector: 'ac-player-list',
  templateUrl: './player-list.component.html',
})
export class PlayerListComponent {
  readonly errorMessage = signal<string | null>(null);
  readonly isLoading = signal(true);

  private readonly playerService = inject(PlayerService);

  private readonly loadedPlayers = toSignal(
    forkJoin({
      malePlayers: this.playerService.getMalePlayers(),
      femalePlayers: this.playerService.getFemalePlayers(),
    }).pipe(
      catchError(() => {
        this.errorMessage.set('Unable to retrieve players');
        return of(EMPTY_PLAYER_RESULTS);
      }),
      finalize(() => this.isLoading.set(false)),
    ),
    { initialValue: EMPTY_PLAYER_RESULTS },
  );

  readonly malePlayers = computed(() => this.loadedPlayers().malePlayers);
  readonly femalePlayers = computed(() => this.loadedPlayers().femalePlayers);
}