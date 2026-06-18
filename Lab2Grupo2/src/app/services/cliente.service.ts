import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { catchError, map, Observable, of } from 'rxjs';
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
}
