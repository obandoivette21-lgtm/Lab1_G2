export interface Respuesta<T> {
  esCorrecto: boolean;
  mensaje: string;
  datos: T;
}
