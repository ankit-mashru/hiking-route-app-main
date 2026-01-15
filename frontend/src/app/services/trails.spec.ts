import { TestBed } from '@angular/core/testing';

import { TrailsService } from './trails';

describe('Trails', () => {
  let service: TrailsService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TrailsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
