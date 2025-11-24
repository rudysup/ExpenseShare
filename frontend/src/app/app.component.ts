import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClientModule, HttpClient } from '@angular/common/http';

interface Expense {
  id: string;
  title: string;
  amount: number;
  paidByUserName: string;
  createdAt: string;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  expenses: Expense[] = [];
  newExpense = { title: '', amount: 0, paidByUserName: 'Me' };

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.load(); // ← This loads real data from DB on start
  }

  load(): void {
    this.http.get<Expense[]>('http://localhost:5000/api/expenses')
      .subscribe(data => this.expenses = data);
  }

  add(): void {
    if (!this.newExpense.title.trim() || this.newExpense.amount <= 0) {
      return; // Silently do nothing if invalid
    }

    const payload = {
      title: this.newExpense.title.trim(),
      amount: Number(this.newExpense.amount),
      paidByUserId: '00000000-0000-0000-0000-000000000001',
      paidByUserName: this.newExpense.paidByUserName || 'Me'
    };

    this.http.post('http://localhost:5000/api/expenses', payload)
      .subscribe({
        next: () => {
          this.newExpense = { title: '', amount: 0, paidByUserName: 'Me' };
          this.load(); // Refresh list from DB
        },
        error: () => {
          alert('Save failed – check API is running');
        }
      });
  }
}