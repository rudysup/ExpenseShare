import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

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
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  expenses: Expense[] = [];
  newExpense = { title: '', amount: 0, paidByUserName: 'Me' };
  private apiUrl = 'http://localhost:5000/api/expenses';

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadExpenses();
  }

  loadExpenses(): void {
    this.http.get<Expense[]>(this.apiUrl).subscribe({
      next: (data) => {
        this.expenses = data;
        console.log('LOADED ON STARTUP:', data.length, 'expenses');
        this.cdr.detectChanges();  // THIS LINE FIXES THE ZERO LIST
      },
      error: (err) => console.error('LOAD ERROR:', err)
    });
  }

  add(): void {
    if (!this.newExpense.title.trim() || this.newExpense.amount <= 0) return;

    const payload = {
      title: this.newExpense.title.trim(),
      amount: +this.newExpense.amount,
      paidByUserId: '00000000-0000-0000-0000-000000000001',
      paidByUserName: this.newExpense.paidByUserName || 'Me'
    };

    this.http.post(this.apiUrl, payload).subscribe({
      next: () => {
        this.newExpense = { title: '', amount: 0, paidByUserName: 'Me' };
        this.loadExpenses();
      }
    });
  }
}