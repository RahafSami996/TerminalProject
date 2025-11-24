import { TestBed } from '@angular/core/testing';

import { CRMTerminalServices } from './crm-terminal-services';

describe('CRMTerminalServices', () => {
  let service: CRMTerminalServices;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CRMTerminalServices);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
