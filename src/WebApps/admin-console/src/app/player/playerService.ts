import { Injectable } from '@angular/core';
import { Gender, Player, Plays } from './player';

@Injectable({ providedIn: 'root' })
export class PlayerService {

  getPlayers(): readonly Player[] {
    return this.players;
  }
  
  private readonly players: readonly Player[] = [
    {
      playerId: 1,
      firstName: 'Roger',
      lastName: 'Federer',
      plays: Plays.RightHanded,
      gender: Gender.Male,
      singlesRank: 1,
      singlesRankPoints: 12000
    },
    {
      playerId: 2,
      firstName: 'Rafael',
      lastName: 'Nadal',
      plays: Plays.LeftHanded,
      gender: Gender.Male,
      singlesRank: 2,
      singlesRankPoints: 10000
    },
    {
      playerId: 3,
      firstName: 'Novak',
      lastName: 'Djokovic',
      plays: Plays.RightHanded,
      gender: Gender.Male,
      singlesRank: 3,
      singlesRankPoints: 9000
    },
    {
      playerId: 4,
      firstName: 'Serena',
      lastName: 'Williams',
      plays: Plays.RightHanded,
      gender: Gender.Female,
      singlesRank: 1,
      singlesRankPoints: 8500
    },
    {
      playerId: 5,
      firstName: 'Venus',
      lastName: 'Williams',
      plays: Plays.RightHanded,
      gender: Gender.Female,
      singlesRank: 2,
      singlesRankPoints: 8000
    }
  ];
}