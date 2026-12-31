import { TestBed } from '@angular/core/testing';
import { SpecialtyApi } from './specialty-api';

describe('SpecialtyApi', () => {
  let service: SpecialtyApi;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SpecialtyApi);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
