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
    return this.http.get<readonly Player[]>(this.tournamentsUrl + '/gender/0');
  }
  
  getFemalePlayers(): Observable<readonly Player[]> {
    return this.http.get<readonly Player[]>(this.tournamentsUrl + '/gender/1');
  }
}