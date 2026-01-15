import { Component, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TrailsService } from '../../services/trails';
import { Trail } from '../../models/trail.model';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-home',
  templateUrl: './home.html',
  imports: [FormsModule, CommonModule, RouterModule]
})
export class HomeComponent implements OnInit {
  searchQuery = '';
  featuredTrails: Trail[] = [];

  constructor(
    private router: Router,
    private trailsService: TrailsService
  ) { }

  ngOnInit(): void {
    this.trailsService.getAll().subscribe(all => {
      this.featuredTrails = all.slice(0, 3);
    });
  }

  handleSearch(): void {
    const q = this.searchQuery?.trim();
    if (q) {
      this.router.navigate(['/search'], { queryParams: { q } });
    }
  }

  onEnterKey(e: KeyboardEvent): void {
    if (e.key === 'Enter') this.handleSearch();
  }

  openTrail(id: string): void {
    this.router.navigate(['/trail', id]);
  }

  viewAllTrails(): void {
    this.router.navigate(['/search']);
  }

  difficultyBadgeClass(difficulty: any): string {
    // Tailwind-only styling. Adjust names based on your exact difficulty values.
    if (difficulty === 'Easy') return 'bg-green-600 text-white';
    if (difficulty === 'Moderate') return 'bg-gray-200 text-gray-900';
    return 'bg-red-600 text-white';
  }
}

// import { Component } from '@angular/core';
// import { FormsModule } from '@angular/forms';
// import { Router } from '@angular/router';

// @Component({
//   selector: 'app-home',
//   templateUrl: './home.html',
//   imports: [FormsModule],
// })
// export class HomeComponent {
//   q = '';

//   constructor(private router: Router) {}

//   onSearch() {
//     this.router.navigate(['/search'], { queryParams: { q: this.q } });
//   }
// }
