import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { PersonasLista } from './components/personas-lista/personas-lista';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [PersonasLista],
  template: '<app-personas-lista></app-personas-lista>'
})
export class App {
  protected readonly title = signal('PruebaTecnicaFrontend');
}
