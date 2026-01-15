export interface Trail {
  id: string;
  ImgUrl: string;
  name: string;
  location: string;
  long: number;
  lat: number;
  // Extended properties for UI
  difficulty?: 'Easy' | 'Moderate' | 'Hard';
  rating?: number;
  reviews?: number;
  description?: string;
  elevation?: number;
  bestSeason?: string;
  highlights?: string[];
}