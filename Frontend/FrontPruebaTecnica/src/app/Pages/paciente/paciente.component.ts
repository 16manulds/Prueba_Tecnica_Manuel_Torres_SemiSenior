import { Component, inject, Input } from '@angular/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { PacienteService } from '../../Service/paciente.service';
import { Router } from '@angular/router';
import { Paciente } from '../../Models/Paciente';

@Component({
  selector: 'app-paciente',
  standalone: true,
  imports: [
    MatButtonModule,
    MatCheckboxModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule
  ],
  templateUrl: './paciente.component.html',
  styleUrl: './paciente.component.css'
})
export class PacienteComponent {
  @Input('id') idPaciente!: number;
  private pacienteServicio = inject(PacienteService);
  private form = inject(FormBuilder);
  private router = inject(Router);

  public pacienteForm: FormGroup = this.form.group({
    tipoDocumento: [''],
    documento: [''],
    nombrePaciente: [''],
    fechaNacimiento: [''],
    correo: [''],
    genero: [''],
    direccion: [''],
    telefono: [''],
    activo: [true]
  });

  guardar(): void {
  const raw = this.pacienteForm.value;

  const objeto = {
    idPaciente: 0,
    tipoDocumento: raw.tipoDocumento?.trim() ?? '',
    documento: raw.documento?.trim() ?? '',
    nombrePaciente: raw.nombrePaciente?.trim() ?? '',
    fechaNacimiento: raw.fechaNacimiento, // asegúrate de que no vaya vacío ""
    correo: raw.correo?.trim() ?? '',
    genero: raw.genero?.trim() ?? '',
    direccion: raw.direccion?.trim() ?? '',
    telefono: raw.telefono?.trim() ?? '',
    activo: raw.activo ? 1 : 0
  };

  this.pacienteServicio.crear(objeto as any).subscribe({
    next: () => this.router.navigate(['/inicio']), // ajusta a tu ruta real
    error: (err) => console.error('Detalle 400:', err.error)
  });
}
}