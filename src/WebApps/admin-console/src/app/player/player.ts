export enum Gender {
  Male = 'Male',
  Female = 'Female'
}

export enum Plays {
  RightHanded = 'RightHanded',
  LeftHanded = 'LeftHanded'
}

export const genderLabels: Readonly<Record<Gender, string>> = {
  [Gender.Male]: 'Male',
  [Gender.Female]: 'Female'
};

export const playsLabels: Readonly<Record<Plays, string>> = {
  [Plays.RightHanded]: 'Right Handed',
  [Plays.LeftHanded]: 'Left Handed'
};

export interface Player {
  playerId: number,
  firstName: string,
  lastName: string,
  plays: Plays,
  gender: Gender,
  singlesRank: number,
  singlesRankPoints: number
}