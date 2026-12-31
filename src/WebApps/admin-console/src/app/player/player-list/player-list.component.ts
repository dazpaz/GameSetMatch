import { Component, inject } from '@angular/core';
import { PlayerService } from '../playerService';

@Component({
  imports: [],
  selector: 'ac-player-list',
  templateUrl: './player-list.component.html',
})
export class PlayerListComponent {
  private readonly playerService = inject(PlayerService);

  readonly malePlayers = this.playerService.getMalePlayers();
  readonly femalePlayers = this.playerService.getFemalePlayers();
}