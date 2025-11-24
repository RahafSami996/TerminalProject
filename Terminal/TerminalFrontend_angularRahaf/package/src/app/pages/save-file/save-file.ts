import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

@Component({
  selector: 'app-save-file',
  imports: [ FormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatCardModule],
  templateUrl: './save-file.html',
  styleUrl: './save-file.scss'
})
export class SaveFile {
  textContent: string = '';

  saveFile() {
    const blob = new Blob([this.textContent], { type: 'text/plain' });
    const url = URL.createObjectURL(blob);

    const a = document.createElement('a');
    a.href = url;
    a.download = 'my-text-file.txt'; // اسم الملف
    a.click();

    URL.revokeObjectURL(url);
  }
}
