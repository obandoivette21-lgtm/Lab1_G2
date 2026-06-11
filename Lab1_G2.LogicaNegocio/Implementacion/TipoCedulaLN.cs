using System;
using System.Collections.Generic;
using AutoMapper;
using Lab1_G2.Dominio.Entidades;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazAD;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.LogicaNegocio.Implementacion
{
    public class TipoCedulaLN : ITipoCedulaLN
    {
        private readonly IUnidadTrabajoEF _unidadTrabajo;
        private readonly IMapper _mapper;

        public TipoCedulaLN(IUnidadTrabajoEF unidadTrabajo, IMapper mapper)
        {
            _unidadTrabajo = unidadTrabajo ?? throw new ArgumentNullException(nameof(unidadTrabajo));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public Respuesta<TTipoCedula> Insertar(TTipoCedula clase)
        {
            try
            {
                var entity = _mapper.Map<TipoCedula>(clase);

                var repo = _unidadTrabajo.Repositorio<TipoCedula>();
                repo.Insertar(entity);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TTipoCedula>(entity);
                return new Respuesta<TTipoCedula>(resultDto, true, "Tipo de cédula insertado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TTipoCedula>(default, false, $"Error al insertar el tipo de cédula: {ex.Message}");
            }
        }

        public Respuesta<TTipoCedula> Modificar(TTipoCedula clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<TipoCedula>();
                var existing = repo.Buscar(clase.TipoCedula1);
                if (existing == null)
                {
                    return new Respuesta<TTipoCedula>(default, false, "Tipo de cédula no encontrado para modificar.");
                }

                _mapper.Map(clase, existing);

                repo.Modificar(existing);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TTipoCedula>(existing);
                return new Respuesta<TTipoCedula>(resultDto, true, "Tipo de cédula modificado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TTipoCedula>(default, false, $"Error al modificar el tipo de cédula: {ex.Message}");
            }
        }

        public Respuesta<bool> Eliminar(TTipoCedula clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<TipoCedula>();
                var existing = repo.Buscar(clase.TipoCedula1);
                if (existing == null)
                {
                    return new Respuesta<bool>(false, false, "Tipo de cédula no encontrado para eliminar.");
                }

                repo.Eliminar(existing);
                _unidadTrabajo.GuardarCambios();

                return new Respuesta<bool>(true, true, "Tipo de cédula eliminado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<bool>(false, false, $"Error al eliminar el tipo de cédula: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TTipoCedula>> Obtener(TTipoCedula clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<TipoCedula>();
                var results = repo.Obtener(p => 
                    (string.IsNullOrEmpty(clase.Descripcion) || p.Descripcion.Contains(clase.Descripcion))
                );

                var listDto = _mapper.Map<IEnumerable<TTipoCedula>>(results);
                return new Respuesta<IEnumerable<TTipoCedula>>(listDto, true, "Búsqueda de tipos de cédula finalizada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TTipoCedula>>(default, false, $"Error al obtener los tipos de cédula: {ex.Message}");
            }
        }

        public Respuesta<TTipoCedula> Buscar(TTipoCedula clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<TipoCedula>();
                var existing = repo.Buscar(clase.TipoCedula1);
                if (existing == null)
                {
                    return new Respuesta<TTipoCedula>(default, false, "Tipo de cédula no encontrado.");
                }

                var resultDto = _mapper.Map<TTipoCedula>(existing);
                return new Respuesta<TTipoCedula>(resultDto, true, "Tipo de cédula encontrado.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TTipoCedula>(default, false, $"Error al buscar el tipo de cédula: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TTipoCedula>> Listar()
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<TipoCedula>();
                var list = repo.Listar();
                var listDto = _mapper.Map<IEnumerable<TTipoCedula>>(list);
                return new Respuesta<IEnumerable<TTipoCedula>>(listDto, true, "Listado de tipos de cédula obtenido.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TTipoCedula>>(default, false, $"Error al obtener la lista de tipos de cédula: {ex.Message}");
            }
        }
    }
}
