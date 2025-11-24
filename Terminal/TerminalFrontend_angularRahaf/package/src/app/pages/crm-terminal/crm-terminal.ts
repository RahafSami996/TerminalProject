import { CommonModule } from '@angular/common';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatSortModule } from '@angular/material/sort';
import { MaterialModule } from 'src/app/material.module';
import { CRMTerminalServices } from 'src/app/services/crm-terminal-services';
import { ActivatedRoute } from '@angular/router';
import { TablerIconsModule } from 'angular-tabler-icons';
import { provideNativeDateAdapter } from '@angular/material/core';
import { ToastrService } from 'ngx-toastr';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-crm-terminal',
  templateUrl: './crm-terminal.html',
  styleUrls: ['./crm-terminal.scss'], 
  providers: [provideNativeDateAdapter()],
  standalone: true, 
  imports: [
    CommonModule,
    FormsModule,
    MaterialModule,
    MatTableModule,
    MatSortModule,
    TablerIconsModule,
    MatCardModule
    
  ]
})
export class CrmTerminal implements OnInit {
  terminals: any[] = [];
  searchId!: number;
  selectedTerminal: any = {};
  tickets: any[] = [];

  displayedColumns: string[] = [
    'ticketId','ticketPriority','ticketAssignDateTime','ticketTypeName','technician','status','lastResponse','lastResponseDate'
  ];

  constructor(
    private terminalService: CRMTerminalServices,
    private route: ActivatedRoute,
    private cd: ChangeDetectorRef,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.terminals = [];
  }

  searchTerminal(id: string) {
    if (!id) {
      this.toastr.info('Please enter a Terminal ID to search');
      return;
    }

    const terminalId = Number(id);

    this.terminalService.getTerminalById(terminalId).subscribe({
      next: (res) => {
        if (res) {
          this.terminals = [res];
          this.selectedTerminal = res;
          this.loadTickets(res.terminalId);
        } else {
          this.terminals = [];
          this.selectedTerminal = {};
          this.tickets = [];
        }
      },
      error: (err) => {
        console.error('Terminal not found:', err);
        this.terminals = [];
        this.selectedTerminal = {};
        this.tickets = [];
      }
    });
  }

  loadTickets(terminalId: number) {
    this.terminalService.getTicketsByTerminal(terminalId).subscribe({
      next: (res) => {
        this.tickets = res;
        this.cd.detectChanges();
        console.log(this.tickets);
      },
      error: (err) => {
        console.error('Failed to load tickets', err);
        this.tickets = [];
      }
    });
  }

  save16DigitId(term: any) {
    if (term && term.terminal_16_Id) {
      const originalId = this.terminals.find(t => t.terminalId === term.terminalId)?.terminal_16_Id?.toString();
  
      if (!originalId) {
        this.toastr.error('Original 16-digit ID not found!');
        return;
      }
  
      const newIdStr = term.terminal_16_Id.toString();
  
      if (newIdStr.length !== 16) {
        this.toastr.warning('16-digit ID must be exactly 16 digits.');
        term.terminal_16_Id = originalId;
        return;
      }
  
      const originalFirst8 = originalId.substring(0, 8);
      const newFirst8 = newIdStr.substring(0, 8);
  
      if (originalFirst8 !== newFirst8) {
        this.toastr.warning('The first 8 digits cannot be changed.');
        term.terminal_16_Id = originalId;
        return;
      }
  
      // إرسال تحديث الرقم عبر API كـ string
      
      this.terminalService.updateTerminal16DigitId(term.terminalId, term.terminal_16_Id).subscribe({
        next: (res: any) => {
          const index = this.terminals.findIndex(t => t.terminalId === term.terminalId);
          if (index !== -1) {
            this.terminals[index].terminal_16_Id = newIdStr; // الاحتفاظ كـ string
          }
          this.toastr.success(res.message);
        },
        error: (err) => {
          console.error('Failed to update 16-digit ID', err);
          this.toastr.error('Failed to save 16-digit ID. Please try again.');
          term.terminal_16_Id = originalId;
        }
      });
  
    } else {
      this.toastr.warning('Please enter a valid 16-digit ID');
    }
  }
  
  
}
