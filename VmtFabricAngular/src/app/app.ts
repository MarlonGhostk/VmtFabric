import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  imports: [CommonModule, FormsModule, RouterLink, RouterLinkActive, RouterOutlet],
  selector: 'app-root',
  templateUrl: './app.html',
})
export class App {
  private readonly router = inject(Router);

  readonly navItems = [
    { label: 'Dashboard', route: '/dashboard', icon: 'space_dashboard' },
    { label: 'Colaboradores', route: '/colaboradores', icon: 'group' },
    { label: 'Clientes', route: '/clientes', icon: 'business_center' },
    { label: 'Plan de carrera', route: '/plan-de-carrera', icon: 'trending_up' },
    { label: 'Evaluaciones', route: '/evaluaciones', icon: 'fact_check' },
    { label: 'Análisis', route: '/analisis', icon: 'query_stats' },
    { label: 'Reportes', route: '/reportes', icon: 'description' },
    { label: 'Usuarios', route: '/usuarios', icon: 'manage_accounts' },
    { label: 'Tecnologías', route: '/tecnologias', icon: 'code' },
    { label: 'Configuración', route: '/configuracion', icon: 'settings' }
  ];

  mobileOpen = false;
  lightMode = false;
  searchTerm = '';

  get currentPath(): string {
    return this.router.url.split('?')[0];
  }

  get pageTitle(): string {
    if (this.currentPath.endsWith('/hitos')) return 'Hitos del plan';
    if (this.currentPath.endsWith('/temas')) return 'Temas de evaluación';
    return this.navItems.find((item) => item.route === this.currentPath)?.label ?? 'Dashboard';
  }

  get pageSubtitle(): string {
    if (this.currentPath.endsWith('/hitos')) return 'Administra los objetivos y avances del plan.';
    if (this.currentPath.endsWith('/temas')) return 'Registra los resultados por tema evaluado.';
    const subtitles: Record<string, string> = {
      '/dashboard': 'Resumen operativo de VmtFabric.',
      '/colaboradores': 'Consulta y administra el equipo de VmtFabric.',
      '/clientes': 'Gestiona la cartera de clientes.',
      '/plan-de-carrera': 'Da seguimiento al desarrollo profesional.',
      '/evaluaciones': 'Consulta y registra evaluaciones.',
      '/analisis': 'Indicadores calculados desde la API.',
      '/reportes': 'Actividad y auditoría del sistema.',
      '/usuarios': 'Administra cuentas y roles.',
      '/tecnologias': 'Mantén el catálogo tecnológico.',
      '/configuracion': 'Consulta los catálogos principales.'
    };
    return subtitles[this.currentPath] ?? 'Resumen operativo de VmtFabric.';
  }

  constructor() {
    this.lightMode = localStorage.getItem('vmtfabric-theme') === 'light';
    this.applyTheme();
  }

  toggleMenu(): void {
    this.mobileOpen = !this.mobileOpen;
  }

  toggleTheme(): void {
    this.lightMode = !this.lightMode;
    localStorage.setItem('vmtfabric-theme', this.lightMode ? 'light' : 'dark');
    this.applyTheme();
  }

  search(): void {
    const term = this.searchTerm.trim();
    void this.router.navigate(['/colaboradores'], { queryParams: term ? { q: term } : {} });
  }

  private applyTheme(): void {
    document.documentElement.classList.toggle('theme-light', this.lightMode);
  }
}
