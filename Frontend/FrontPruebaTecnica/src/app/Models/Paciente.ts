export interface Paciente {
    idPaciente: number;
    tipoDocumento: string;
    documento: string;
    nombrePaciente: string;
    fechaNacimiento: Date;
    correo: string;
    genero: string;
    direccion: string;
    telefono: string;
    activo: boolean;
}