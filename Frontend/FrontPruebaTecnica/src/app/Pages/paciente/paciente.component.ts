import { Component, inject, Input, OnInit } from '@angular/core';

import {MatFormFieldModule} from '@angular/material/form-field';
import {MatInputModule} from '@angular/material/input';
import {MatButtonModule} from '@angular/material/button';
import {FormBuilder, FormGroup, ReactiveFormsModule} from '@angular/forms';

import { PacienteService } from '../../Service/paciente.service';
import { Router } from '@angular/router';
import { Paciente } from '../../Models/Paciente';

@Component({
  selector: 'app-paciente',
  standalone: true,
  imports: [MatButtonModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule],
  templateUrl: './paciente.component.html',
  styleUrl: './paciente.component.css'
})
export class PacienteComponent implements OnInit {

  @Input("id") idPaciente!: number;
  private pacienteServicio = inject(PacienteService);
  public form = inject(FormBuilder);

  public pacienteForm: FormGroup = this.form.group({
    TipoDocumento: [''],
    Documento: [''],
    NombrePaciente: [''],
    FechaNacimiento: [''],
    Correo: [''],
    Genero: [''],
    Direccion: [''],
    Telefono: [''],
    Activo: ['']
  });

  constructor(private router: Router){}

  ngOnInit(): void {
  }

   guardar() {
    const objeto: Paciente = {
      tipoDocumento: this.pacienteForm.get('TipoDocumento')?.value,
      documento: this.pacienteForm.get('Documento')?.value,
      nombrePaciente: this.pacienteForm.get('NombrePaciente')?.value,
      fechaNacimiento: this.pacienteForm.get('FechaNacimiento')?.value,
      correo: this.pacienteForm.get('Correo')?.value,
      genero: this.pacienteForm.get('Genero')?.value,
      direccion: this.pacienteForm.get('Direccion')?.value,
      telefono: this.pacienteForm.get('Telefono')?.value,
      activo: this.pacienteForm.get('Activo')?.value
    }

    this.pacienteServicio.crear(objeto).subscribe(() => {
      this.router.navigate(['/paciente']);
    });

  }

}
