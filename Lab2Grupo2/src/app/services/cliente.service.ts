import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { catchError, Observable, of } from 'rxjs';
import { Cliente } from '../models/Cliente';
import { Respuesta } from '../interfaces/Respuesta';

const baseUrl = environment.baseUrl;

@Injectable({
  providedIn: 'root',
})
export class ClienteService {
  private http = inject(HttpClient);

  listar(): Observable<Respuesta<Cliente[]>> {
    return this.http.get<Respuesta<Cliente[]>>(`${baseUrl}/Cliente`).pipe(
      catchError((error) => {
        console.error('Error al listar clientes:', error);
        return of({ esCorrecto: false, mensaje: 'Error al obtener la lista de clientes.', datos: [] } as Respuesta<Cliente[]>);
      })
    );
  }

  buscar(id: number): Observable<Respuesta<Cliente>> {
    return this.http.get<Respuesta<Cliente>>(`${baseUrl}/Cliente/${id}`).pipe(
      catchError((error) => {
        console.error(`Error al buscar cliente ${id}:`, error);
        return of({ esCorrecto: false, mensaje: `Error al obtener el cliente con id ${id}.`, datos: null as any } as Respuesta<Cliente>);
      })
    );
  }

  insertar(cliente: Cliente): Observable<Respuesta<Cliente>> {
    return this.http.post<Respuesta<Cliente>>(`${baseUrl}/Cliente`, cliente).pipe(
      catchError((error) => {
        console.error('Error al insertar cliente:', error);
        return of({ esCorrecto: false, mensaje: 'Error al guardar el cliente.', datos: null as any } as Respuesta<Cliente>);
      })
    );
  }

  modificar(cliente: Cliente): Observable<Respuesta<Cliente>> {
    return this.http.put<Respuesta<Cliente>>(`${baseUrl}/Cliente`, cliente).pipe(
      catchError((error) => {
        console.error('Error al modificar cliente:', error);
        return of({ esCorrecto: false, mensaje: 'Error al actualizar el cliente.', datos: null as any } as Respuesta<Cliente>);
      })
    );
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${baseUrl}/Cliente/${id}`).pipe(
      catchError((error) => {
        console.error(`Error al eliminar cliente ${id}:`, error);
        return of({ esCorrecto: false, mensaje: 'Error al eliminar el cliente.', datos: false } as Respuesta<boolean>);
      })
    );
  }
}
