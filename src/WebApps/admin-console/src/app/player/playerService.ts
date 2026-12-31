import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Gender, Player, Plays } from './player';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class PlayerService {
  private readonly http = inject(HttpClient);
  private readonly tournamentsUrl = 'https://localhost:7288/players';

  getPlayers(): Observable<readonly Player[]> {
    return this.http.get<readonly Player[]>(this.tournamentsUrl);
  }

  getMalePlayers(): Observable<readonly Player[]> {
    return this.http.get<readonly Player[]>(this.tournamentsUrl + '/gender/' + Gender.Male);
  }
  
  getFemalePlayers(): Observable<readonly Player[]> {
    return this.http.get<readonly Player[]>(this.tournamentsUrl + '/gender/' + Gender.Female);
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
    },
    {
      playerId: 6,
      firstName: 'Andy',
      lastName: 'Murray',
      plays: Plays.RightHanded,
      gender: Gender.Male,
      singlesRank: 4,
      singlesRankPoints: 7500
    },
    {
      playerId: 7,
      firstName: 'Simona',
      lastName: 'Halep',
      plays: Plays.RightHanded,
      gender: Gender.Female,
      singlesRank: 3,
      singlesRankPoints: 7000
    },
    {
      playerId: 8,
      firstName: 'Naomi',
      lastName: 'Osaka',
      plays: Plays.RightHanded,
      gender: Gender.Female,
      singlesRank: 4,
      singlesRankPoints: 6500
    },
    {
      playerId: 9,
      firstName: 'Bianca',
      lastName: 'Andreescu',
      plays: Plays.RightHanded,
      gender: Gender.Female,
      singlesRank: 5,
      singlesRankPoints: 6000
    },
    {
      playerId: 10,
      firstName: 'Ashleigh',
      lastName: 'Barty',
      plays: Plays.RightHanded,
      gender: Gender.Female,
      singlesRank: 6,
      singlesRankPoints: 5500
    }
  ];
}