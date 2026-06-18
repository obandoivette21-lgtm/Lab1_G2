export interface Cliente {
  clienteId: number;
  nombre: string;
  email?: string;
  telefono?: string;
  fechaRegistro?: string;
  activo?: boolean;
  tipoCedula?: number;
}
