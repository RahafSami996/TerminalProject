import { Component, ViewChild } from '@angular/core';
import { TablerIconsModule } from 'angular-tabler-icons';
import { MaterialModule } from 'src/app/material.module';
import { MatButtonModule } from '@angular/material/button';
import {
  ApexChart,
  ChartComponent,
  ApexDataLabels,
  ApexLegend,
  ApexStroke,
  ApexTooltip,
  ApexAxisChartSeries,
  ApexXAxis,
  ApexYAxis,
  ApexGrid,
  ApexPlotOptions,
  ApexFill,
  ApexMarkers,
  ApexResponsive,
  NgApexchartsModule,
} from 'ng-apexcharts';
import { Transaction } from 'src/app/services/transaction';
import { CommonModule } from '@angular/common';


interface month {
  value: string;
  viewValue: string;
}

export interface profitExpanceChart {
  series: ApexAxisChartSeries;
  chart: ApexChart;
  dataLabels: ApexDataLabels;
  plotOptions: ApexPlotOptions;
  yaxis: ApexYAxis;
  xaxis: ApexXAxis;
  fill: ApexFill;
  tooltip: ApexTooltip;
  stroke: ApexStroke;
  legend: ApexLegend;
  grid: ApexGrid;
  marker: ApexMarkers;
}

@Component({
  selector: 'app-profit-expenses',
  imports: [MaterialModule, TablerIconsModule, MatButtonModule, NgApexchartsModule,CommonModule],
  templateUrl: './profit-expenses.component.html',
  styleUrls: ['./profit-expenses.component.css'] 
})
export class AppProfitExpensesComponent {
  topTransactions: any[] = [];
  profitExpanceChart: any;
  loading: boolean = false;

  constructor(private apiService: Transaction) { }

  ngOnInit(): void {
    this.loadTransaction();
  }
  
  loadTransaction() {
    this.loading = true;
  
    // جلب التوكن من localStorage
    const token = localStorage.getItem('token');
    if (!token) {
      console.error("Token not found!");
      this.loading = false; // تأكد من إيقاف الـ loading
      return;
    }
  
    this.apiService.getTopTransactionsForUser(token).subscribe({
      next: (data: any) => {
        console.log('Transactions Data:', data); // تحقق من البيانات المستلمة
  
        if (data && data.length > 0) {
          this.topTransactions = data;  // حفظ المعاملات في مصفوفة
  
          // تشكيل البيانات الخاصة بالشارت
          this.prepareChartData();
        } else {
          console.error("No transactions data available");
        }
  
        // إيقاف الـ loading بعد نجاح العملية
        this.loading = false;
      },
      error: (error) => {
        console.error('Error fetching transactions:', error);
  
        // إيقاف الـ loading عند حدوث خطأ
        this.loading = false;
      }
    });
  }
  // تشكيل البيانات الخاصة بالشارت
  prepareChartData(): void {
    console.log('Top Transactions:', this.topTransactions);  // تحقق من المعاملات المستلمة
    
    // تحويل المبالغ إلى أرقام باستخدام parseFloat
    const transactionAmounts = this.topTransactions.map(transaction => parseFloat(transaction.amount));  // استخدام parseFloat لتحويل Amount إلى رقم
    const transactionIds = this.topTransactions.map(transaction => transaction.transactionId.toString());  // تحويل ID إلى نص ليكون صالحًا للمحور X
  
    // التحقق من وجود بيانات قبل المضي قدمًا
    if (transactionAmounts.length === 0 || transactionIds.length === 0) {
      console.error('No data available to display chart');
      return;
    }
  
    console.log('Transaction Amounts:', transactionAmounts);
    console.log('Transaction IDs:', transactionIds);
  
    // إعداد الشارت
    this.profitExpanceChart = {
      series: [{
        name: "Transaction Amount",
        data: transactionAmounts  // القيم المعروضة على المحور الرأسي (الـ Y)
      }],
      chart: {
        height: 350,
        type: 'bar',  // أو يمكن أن تستخدم "line" أو "pie" حسب التصميم الذي تريده
      },
      plotOptions: {
        bar: {
          columnWidth: '50%',
        }
      },
      dataLabels: {
        enabled: true
      },
      xaxis: {
        categories: transactionIds,  // المعرفات أو أي قيمة تمثل كل معاملة على المحور الأفقي (الـ X)
      },
      yaxis: {
        title: {
          text: 'Amount'
        }
      },
      legend: {
        position: 'top',
        horizontalAlign: 'center'
      },
      tooltip: {
        y: {
          formatter: (value: number) => `Amount: ${value}`
        }
      },
    };
  }
}