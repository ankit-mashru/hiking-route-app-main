import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TrailsService } from '../../services/trails';
import { Trail } from '../../models/trail.model';

@Component({
  selector: 'app-trail-detail',
  templateUrl: './trail-detail.html',
  imports: [CommonModule, RouterModule]
})
export class TrailDetailComponent implements OnInit {
  trail: any; // keep any for now because your trail has extra fields (highlights, bestSeason, etc.)

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private trailsService: TrailsService
  ) { }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id') || '';
    this.trailsService.getById(id).subscribe(trail => {
      this.trail = trail;
    });
  }

  backToResults(): void {
    this.router.navigate(['/search']);
  }

  backToHome(): void {
    this.router.navigate(['/']);
  }

  getDifficultyColor(difficulty: string): string {
    switch (difficulty) {
      case 'Easy':
        return 'bg-green-100 text-green-800';
      case 'Moderate':
        return 'bg-yellow-100 text-yellow-800';
      case 'Hard':
        return 'bg-red-100 text-red-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  }

  ratingPercent(stars: number): number {
    // same hard-coded distribution from TSX
    if (stars === 5) return 75;
    if (stars === 4) return 20;
    if (stars === 3) return 5;
    return 0;
  }

  getTrailType(): string {
    return this.trail?.id === '3' ? 'Loop' : 'Out & Back';
  }

  dogsAllowedText(): string {
    const difficulty = this.trail?.difficulty;
    return difficulty === 'Easy' ? 'Yes, on leash' : 'Check local regulations';
  }

  getDirections(): void {
    // placeholder for later (maps / routing)
    alert('Directions feature will be added later.');
  }

  saveToFavorites(): void {
    // placeholder for later (favorites storage)
    alert('Favorites feature will be added later.');
  }
}


// import { Component, OnInit } from '@angular/core';
// import { ActivatedRoute } from '@angular/router';
// import { TrailsService } from '../../services/trails';
// import { Trail } from '../../models/trail.model';

// @Component({
//   selector: 'app-trail-detail',
//   templateUrl: './trail-detail.html',
//   imports: []
// })
// export class TrailDetailComponent implements OnInit {
//   trail?: Trail;

//   constructor(private route: ActivatedRoute, private trailsService: TrailsService) {}

//   ngOnInit(): void {
//     const id = this.route.snapshot.paramMap.get('id')!;
//     this.trail = this.trailsService.getById(id);
//   }
// }
