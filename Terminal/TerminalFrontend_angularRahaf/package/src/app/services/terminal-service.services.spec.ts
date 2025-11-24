import { TestBed } from '@angular/core/testing';

import { TerminalService } from './terminal-service.services';

describe('TerminalServiceServices', () => {
  let service: TerminalService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TerminalService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
