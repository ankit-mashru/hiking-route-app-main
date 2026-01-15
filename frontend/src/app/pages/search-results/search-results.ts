import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TrailsService } from '../../services/trails';
import { Trail } from '../../models/trail.model';
import { Subscription } from 'rxjs';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-search-results',
  templateUrl: './search-results.html',
  imports: [FormsModule, CommonModule]
})
export class SearchResultsComponent implements OnInit, OnDestroy {
  private sub?: Subscription;

  searchQuery = '';

  difficultyFilter: string = 'all';
  sortBy: string = 'rating';

  allTrails: Trail[] = [];
  filteredAndSortedTrails: Trail[] = [];

  constructor(
    private router: Router,
    private route: ActivatedRoute,
    private trailsService: TrailsService
  ) { }

  ngOnInit(): void {
    this.sub = this.route.queryParams.subscribe(params => {
      this.searchQuery = (params['q'] || '').trim();

      const trails$ = this.searchQuery
        ? this.trailsService.search(this.searchQuery)
        : this.trailsService.getAll();

      trails$.subscribe(trails => {
        this.allTrails = trails;
        this.applyFilters();
      });
    });
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }

  backToHome(): void {
    this.router.navigate(['/']);
  }

  openTrail(id: string): void {
    this.router.navigate(['/trail', id]);
  }

  applyFilters(): void {
    let result = [...this.allTrails];

    // Search query filter
    if (this.searchQuery) {
      const q = this.searchQuery.toLowerCase();
      result = result.filter((trail: any) => {
        const name = (trail.name || '').toLowerCase();
        const location = (trail.location || '').toLowerCase();
        const difficulty = (trail.difficulty || '').toLowerCase();
        return name.includes(q) || location.includes(q) || difficulty.includes(q);
      });
    }

    // Difficulty filter
    if (this.difficultyFilter !== 'all') {
      result = result.filter((trail: any) => trail.difficulty === this.difficultyFilter);
    }

    // Sorting
    result.sort((a: any, b: any) => {
      switch (this.sortBy) {
        case 'rating':
          return (b.rating ?? 0) - (a.rating ?? 0);
        case 'distance':
          // shortest first
          return (a.distance ?? a.distanceKm ?? 0) - (b.distance ?? b.distanceKm ?? 0);
        case 'elevation':
          return (b.elevation ?? b.elevationGainM ?? 0) - (a.elevation ?? a.elevationGainM ?? 0);
        default:
          return 0;
      }
    });

    this.filteredAndSortedTrails = result;
  }

  difficultyBadgeClass(difficulty: any): string {
    if (difficulty === 'Easy') return 'bg-green-600 text-white';
    if (difficulty === 'Moderate') return 'bg-gray-200 text-gray-900';
    return 'bg-red-600 text-white';
  }

  trailsCountLabel(): string {
    const n = this.filteredAndSortedTrails.length;
    return `${n} trail${n !== 1 ? 's' : ''}`;
  }
}


// import { Component, OnInit } from '@angular/core';
// import { ActivatedRoute, Router } from '@angular/router';
// import { TrailsService } from '../../services/trails';
// import { Trail } from '../../models/trail.model';

// @Component({
//   selector: 'app-search-results',
//   templateUrl: './search-results.html',
//   imports: []
// })
// export class SearchResultsComponent implements OnInit {
//   q = '';
//   results: Trail[] = [];

//   constructor(
//     private route: ActivatedRoute,
//     private router: Router,
//     private trailsService: TrailsService
//   ) {}

//   ngOnInit(): void {
//     this.route.queryParams.subscribe(params => {
//       this.q = params['q'] || '';
//       this.results = this.trailsService.search(this.q);
//     });
//   }

//   openTrail(id: string) {
//     this.router.navigate(['/trail', id]);
//   }
// }
