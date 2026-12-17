import { Routes } from '@angular/router';
import { InicioComponent } from './Pages/inicio/inicio.component';
import { PacienteComponent } from './Pages/paciente/paciente.component';

export const routes: Routes = [
    {path: '', component: InicioComponent},
    {path: 'inicio', component: InicioComponent},
    {path: 'paciente/:id', component: PacienteComponent}
];
