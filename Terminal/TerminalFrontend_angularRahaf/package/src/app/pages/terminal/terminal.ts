import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router'; 
import { TerminalDTO } from '../../models/terminal.model';
import { FormsModule } from '@angular/forms';
import { TerminalService } from 'src/app/services/terminal-service.services';
import { CoreService } from 'src/app/services/core.service';
import { BreakpointObserver } from '@angular/cdk/layout';
import { MatSidenav, MatSidenavContent } from '@angular/material/sidenav';
import { Subscription } from 'rxjs';
import { MaterialModule } from 'src/app/material.module';
import { NgScrollbarModule } from 'ngx-scrollbar';
import { TablerIconsModule } from 'angular-tabler-icons';
import { AppNavItemComponent } from 'src/app/layouts/full/sidebar/nav-item/nav-item.component';
import { SidebarComponent } from 'src/app/layouts/full/sidebar/sidebar.component';
import { HeaderComponent } from 'src/app/layouts/full/header/header.component';
import { AppTopstripComponent } from 'src/app/layouts/full/top-strip/topstrip.component';
import { navItems } from 'src/app/layouts/full/sidebar/sidebar-data';


@Component({
  selector: 'app-terminal',
  standalone: true,
  imports: [CommonModule, RouterModule,FormsModule,RouterModule,
      AppNavItemComponent,
      MaterialModule,
      CommonModule,
      SidebarComponent,
      NgScrollbarModule,
      TablerIconsModule,
      HeaderComponent,
      AppTopstripComponent], 
  templateUrl: './terminal.html',
  styleUrls: ['./terminal.css']
})
export class TerminalComponent implements OnInit {
  terminals: any[] = [];          
  paginatedTerminals: TerminalDTO[] = [];
  selectedTerminal: any = null;
  terminalId: string | null = null;
  terminal: any;


  // Pagination variables
  currentPage: number = 1;
  itemsPerPage: number = 10;
  totalPages: number = 0;


  username: string = '';
 showUserMenu: boolean = false;
 searchId: string = '';
 loading: boolean = false;

 navItems = navItems;

 @ViewChild('leftsidenav')
 public sidenav: MatSidenav;
 resView = false;
 @ViewChild('content', { static: true }) content!: MatSidenavContent;
 //get options from service
 options = this.settings.getOptions();
 private layoutChangesSubscription = Subscription.EMPTY;
 private isMobileScreen = false;
 private isContentWidthFixed = true;
 private isCollapsedWidthFixed = false;
 private htmlElement!: HTMLHtmlElement;

 get isOver(): boolean {
   return this.isMobileScreen;
 }

 
  constructor(
    private terminalService: TerminalService,
    private router: Router,
    private route: ActivatedRoute,
    private settings: CoreService,
    private breakpointObserver: BreakpointObserver,
  ) {}

  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      const page = Number(params.get('page')) || 1;
      this.loadTerminals(page);
    });
  }

  // loadData() {
  //   this.loading = true;
  //   setTimeout(() => {
  //     this.loading = false;
  //   }, 18000); // بعد 3 ثواني تختفي
  // }
  
  loadTerminals(page: number) {
    this.loading = true;
    // جلب التوكن من localStorage
    const token = localStorage.getItem('token');
    if (!token) {
      console.error("Token not found!");
      return;
    }
    this.loading = true;
    this.terminalService.getTerminalsForUser(token, page, this.itemsPerPage)
      .subscribe({
        next: (res) => {
          this.terminals = res.data;
          this.totalPages = res.totalPages;
          this.currentPage = res.currentPage;
        },
        error: (err) => console.error(err),
        complete: () => this.loading = false
      });
  }

  searchTerminal() {
    if (!this.searchId.trim()) {
      console.warn("Please enter a Terminal ID.");
      return;
    }
  
    this.terminalService.getTerminalById(this.searchId).subscribe({
      next: (res) => {
        if (res) {
          this.terminals = [res]; // عرض النتيجة في الجدول فقط
          this.totalPages = 1;
          this.currentPage = 1;
        } else {
          this.terminals = [];
        }
      },
      error: (err) => {
        console.error('Terminal not found:', err);
        this.terminals = [];
      }
    });
  }
  
  setPage(page: number) {
    if (page < 1 || page > this.totalPages) return;
    this.loadTerminals(page);
  }
  
  getPages(): number[] {
    const total = this.totalPages;
    const current = this.currentPage;
    const maxPagesToShow = 7; // عدد أرقام الصفحات الظاهرة
    const pages: number[] = [];
  
    let startPage = Math.max(current - Math.floor(maxPagesToShow / 2), 1);
    let endPage = startPage + maxPagesToShow - 1;
  
    if (endPage > total) {
      endPage = total;
      startPage = Math.max(endPage - maxPagesToShow + 1, 1);
    }
  
    for (let i = startPage; i <= endPage; i++) {
      pages.push(i);
    }
  
    return pages;
  }
  
  toggleUserMenu() {
    this.showUserMenu = !this.showUserMenu;
  }
  
  openDetails(terminal: any) {
    const id = terminal.id;
    this.terminalService.getTerminalById(id).subscribe({
      next: data => this.selectedTerminal = data,
      error: err => console.error(err)
    });
  }
  
  closeDetails() {
    this.selectedTerminal = null;
  }
  
  
  
  viewProfile() {
    this.router.navigate(['/profile']);
  }



  ngOnDestroy() {
    this.layoutChangesSubscription.unsubscribe();
  }

  toggleCollapsed() {
    this.isContentWidthFixed = false;
    this.options.sidenavCollapsed = !this.options.sidenavCollapsed;
    this.resetCollapsedState();
  }

  resetCollapsedState(timer = 400) {
    setTimeout(() => this.settings.setOptions(this.options), timer);
  }

  onSidenavClosedStart() {
    this.isContentWidthFixed = false;
  }

  onSidenavOpenedChange(isOpened: boolean) {
    this.isCollapsedWidthFixed = !this.isOver;
    this.options.sidenavOpened = isOpened;
    //this.settings.setOptions(this.options);
  }
}