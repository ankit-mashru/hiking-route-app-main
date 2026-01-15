import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { Trail } from '../models/trail.model';

@Injectable({ providedIn: 'root' })
export class TrailsService {
  private apiUrl = 'http://localhost:5093';

  constructor(private http: HttpClient) { }

  getAll(): Observable<Trail[]> {
    // Current backend doesn't have a getAll, so we might simulate it or search empty
    // For now, let's just return an empty array or simulate a default search if backend supports it.
    // However, looking at controllers, we only have Search and Place.
    // Let's use a default search for "mountain" or similar to populate homepage
    return this.search('mountain');
  }

  getById(id: string): Observable<Trail | undefined> {
    return this.http.get<PlaceDetailDto>(`${this.apiUrl}/Place/${id}`).pipe(
      map(dto => this.mapToTrail(dto)),
      catchError(() => of(undefined))
    );
  }

  search(query: string): Observable<Trail[]> {
    return this.http.get<PlaceDto[]>(`${this.apiUrl}/Search?query=${query}`).pipe(
      map(dtos => dtos.map(dto => this.mapToTrailFromSearch(dto)))
    );
  }

  private mapToTrail(dto: PlaceDetailDto): Trail {
    // Generate deterministic mock data based on ID or name hash
    const mock = this.getMockData(dto.placeId);

    return {
      id: dto.placeId,
      name: dto.name,
      location: dto.formattedAddress || 'Unknown Location',
      lat: dto.lat,
      long: dto.lng,
      ImgUrl: mock.img,
      difficulty: mock.difficulty,
      rating: dto.rating || 4.5,
      reviews: Math.floor(Math.random() * 500) + 50,
      description: 'A beautiful trail offering stunning views and a chance to reconnect with nature. Perfect for hikers of all levels looking for an adventure.',
      elevation: Math.floor(Math.random() * 2000) + 500,
      bestSeason: 'May - October',
      highlights: ['Panoramic views', 'Wildflowers', 'Waterfall']
    };
  }

  private mapToTrailFromSearch(dto: PlaceDto): Trail {
    const mock = this.getMockData(dto.placeId);

    return {
      id: dto.placeId,
      name: dto.name,
      location: dto.formattedAddress || 'Unknown Location',
      lat: dto.lat,
      long: dto.lng,
      ImgUrl: mock.img,
      difficulty: mock.difficulty,
      rating: dto.ratingF || 4.2,
      reviews: Math.floor(Math.random() * 500) + 50,
      description: 'Experience the great outdoors with this amazing trail.',
      elevation: Math.floor(Math.random() * 2000) + 500
    };
  }

  private getMockData(id: string): { difficulty: 'Easy' | 'Moderate' | 'Hard', img: string } {
    const difficulties: ('Easy' | 'Moderate' | 'Hard')[] = ['Easy', 'Moderate', 'Hard'];
    // Simple hash-like selection
    const index = id.length % 3;

    const images = [
      'https://images.unsplash.com/photo-1551632811-561732d1e306?ixlib=rb-4.0.3&auto=format&fit=crop&w=1000&q=80',
      'https://images.unsplash.com/photo-1478131143081-80f7f84ca84d?ixlib=rb-4.0.3&auto=format&fit=crop&w=1000&q=80',
      'https://images.unsplash.com/photo-1501555088652-021faa106b9b?ixlib=rb-4.0.3&auto=format&fit=crop&w=1000&q=80',
    ];

    return {
      difficulty: difficulties[index],
      img: images[index]
    };
  }
}

interface PlaceDto {
  placeId: string;
  name: string;
  formattedAddress?: string;
  lat: number;
  lng: number;
  ratingF?: number;
}

interface PlaceDetailDto {
  placeId: string;
  name: string;
  formattedAddress?: string;
  lat: number;
  lng: number;
  rating?: number;
  googleMapsUri?: string;
  types: string[];
}

