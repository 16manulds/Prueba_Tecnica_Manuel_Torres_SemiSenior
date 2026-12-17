import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Paciente } from '../Models/Paciente';
import { appSettings } from '../Settings/appsettings';

@Injectable({
  providedIn: 'root'
})
export class PacienteService {

  private http = inject(HttpClient);
  private apiUrl = appSettings.apiUrl + 'pacientes';

  constructor() { }

  listar() {
    return this.http.get<Paciente[]>(`${this.apiUrl}/listarPacientes`);
    console.log('ApiUrl: ' + this.apiUrl);
  }

  crear(obj: Paciente){
    return this.http.post<Paciente>(`${this.apiUrl}/crearPaciente`, obj);
  }


}
