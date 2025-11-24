import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ToastrService } from 'ngx-toastr';
import { SiriLogServive } from 'src/app/services/siri-log-servive';

@Component({
  selector: 'app-siri-log',
  imports: [FormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatCardModule],
  templateUrl: './siri-log.html',
  styleUrl: './siri-log.scss'
})
export class SiriLog {
  msgEng = '';
  result = '';

  constructor(private siriLog: SiriLogServive,private toastr: ToastrService) {}

  create() {
    this.siriLog.createNotice({ msgEng: this.msgEng })
      .subscribe({
        next: (res) => {
          this.toastr.success('Created Successfully ✔️');
          this.msgEng = '';       // <<< تفريغ الـ TextArea
        },
        error: (err) => {
          this.toastr.error('Error creating notice ❌');
        }
      });
}
}