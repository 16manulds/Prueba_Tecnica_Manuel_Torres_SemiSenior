import { Component, inject } from '@angular/core';

import {MatCardModule} from '@angular/material/card';
import {MatTableModule} from '@angular/material/table';
import {MatIconModule} from '@angular/material/icon';
import {MatDividerModule} from '@angular/material/divider';
import {MatButtonModule} from '@angular/material/button';
import { Paciente } from '../../Models/Paciente';
import { PacienteService } from '../../Service/paciente.service';
import { Router } from '@angular/router';


@Component({
  selector: 'app-inicio',
  standalone: true,
  imports: [MatTableModule, MatIconModule, MatDividerModule, MatButtonModule, MatCardModule],
  templateUrl: './inicio.component.html',
  styleUrl: './inicio.component.css'
})
export class InicioComponent {

  private pacientes = inject(PacienteService);
  public listaPacientes: Paciente[] = [];
  public displayedColumns: string[] = ['tipoDocumento', 'documento', 'nombrePaciente',
    'fechaNacimiento', 'correo', 'genero', 'direccion', 'telefono', 'activo'
  ];

obtenerPacientes() {
  this.pacientes.listar().subscribe((data: Paciente[]) => {
    this.listaPacientes = data;
  });
}

constructor(private router: Router) {
  this.obtenerPacientes();
}

nuevo() {
  this.router.navigate(['/paciente']);
}

}
