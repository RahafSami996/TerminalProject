import { TestBed } from '@angular/core/testing';

import { SiriLogServive } from './siri-log-servive';

describe('SiriLogServive', () => {
  let service: SiriLogServive;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SiriLogServive);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
