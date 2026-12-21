import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartOptions } from 'chart.js';
import { Wind, WindReading } from './services/wind';
import { ChangeDetectorRef } from '@angular/core';


@Component({
  imports: [CommonModule, BaseChartDirective],
  standalone: true,
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})

export class App implements OnInit{

  private windService = inject(Wind);
  private cdr = inject(ChangeDetectorRef);
  
  latestReading: WindReading | null = null;
  selectedDays = 7;
  isLoading = true;
  errorMessage = '';

   // Grafiek configuratie
  public lineChartData: ChartConfiguration<'line'>['data'] = {
    labels: [],
    datasets: [
      {
        data: [],
        label: 'Windsnelheid (km/u)',
        borderColor: '#0d6efd',
        backgroundColor: 'rgba(13, 110, 253, 0.15)',
        fill: true,
        tension: 0.3,
        pointRadius: 2
      },
      {
        data: [],
        label: 'Windstoten (km/u)',
        borderColor: '#dc3545',
        backgroundColor: 'transparent',
        borderDash: [5,5],
        tension: 0.3,
        pointRadius: 1
      }
    ]
  };

  public lineChartOptions: ChartOptions<'line'> = {
    responsive: true,
    maintainAspectRatio: false,
    interaction: {
      mode: 'index',
      intersect: false
    },
    scales: {
      y: {
        beginAtZero: true,
        title: { display: true, text: 'Snelheid (km/u)' }
      }
    }
  };

  ngOnInit(): void {
    this.loadDashboardData();
  }

  loadDashboardData(): void {
    this.isLoading = true;
    this.errorMessage = '';

  // Meest recente meting ophalen

    this.windService.getLatest().subscribe({
      next: (data) => {
        this.latestReading = data;
        this.cdr.detectChanges();
      },
      error: () => (this.errorMessage = 'Kan geen verbinding maken met de API op poort 7180.')
    });

  // Data laatste maand ophalen voor grafiek
    this.loadHistory(this.selectedDays);
  }

  loadHistory(days: number): void {
    this.selectedDays = days;
    this.isLoading = true;

    this.windService.getHistory(days).subscribe({
      next: (readings) => {
        this.updateChart(readings);
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Fout bij het laden van de historische winddata.';
        this.isLoading = false;
      }
    });
  }

  private updateChart(readings: WindReading[]): void {
    const labels = readings.map((r) => {
      const date = new Date(r.recordedAt);
      return date.toLocaleString('nl-BE', {
        day: '2-digit',
        month: '2-digit',
        hour: '2-digit',
        minute: '2-digit'
      });
    });

    this.lineChartData = {
      ...this.lineChartData,
      labels,
      datasets: [
        { ...this.lineChartData.datasets[0], data: readings.map((r) => r.windSpeedKmh) },
        { ...this.lineChartData.datasets[1], data: readings.map((r) => r.windGustKmh) }
      ]
    };

    this.cdr.detectChanges();
  }

  // Zet graden (0-360) om naar kompasrichting
  getCardinalDirection(degrees: number): string {
    const directions = ['N', 'NNO', 'NO', 'ONO', 'O', 'OZO', 'ZO', 'ZZO', 'Z', 'ZZW', 'ZW', 'WZW', 'W', 'WNW', 'NW', 'NNW'];
    const index = Math.round(degrees / 22.5) % 16;
    return directions[index];
  }
}
