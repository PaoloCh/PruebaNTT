import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PersonaService } from '../../services/persona';
import { Persona } from '../../interfaces/persona';

@Component({
  selector: 'app-personas-lista',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './personas-lista.html',
  styleUrl: './personas-lista.css',
})
export class PersonasLista implements OnInit {
  personas: Persona[] = [];
  cargando: boolean = true;
  error: string = '';

  constructor(
    private personaService: PersonaService,
    private cdr: ChangeDetectorRef 
  ) { }

  ngOnInit(): void {
    this.cargarPersonas();
  }

  cargarPersonas(): void {
    this.cargando = true;
    this.error = '';
    
    this.personaService.getPersonas().subscribe({
      next: (data) => {
        console.log('Datos recibidos del backend:', data);
        this.personas = data;
        this.cargando = false;
        this.cdr.detectChanges();
      },
      error: (err) => {        
        this.error = 'Ocurrió un error al intentar conectar con el servidor de NTT Data.';
        this.cargando = false;
        console.error(err);
      }
    });
  }
}