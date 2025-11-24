import { TestBed } from '@angular/core/testing';

import { SaveFileServices } from './save-file-services';

describe('SaveFileServices', () => {
  let service: SaveFileServices;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SaveFileServices);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
