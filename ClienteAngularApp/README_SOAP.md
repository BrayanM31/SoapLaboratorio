# Proyecto Angular - Consumo de Servicio SOAP

Este proyecto es una aplicación Angular que consume un servicio SOAP (ServicioClientesSOA) para gestionar clientes.

## Estructura del Proyecto

- **ClienteAngularApp**: Aplicación Angular que consume el servicio SOAP
- **ServicioClientesSOA**: Servicio SOAP .NET que proporciona operaciones CRUD para clientes

## Componentes del Proyecto Angular

### 1. Servicio SOAP (cliente-soap.service.ts)
- Ubicación: `src/app/services/cliente-soap.service.ts`
- Función: Realiza peticiones HTTP POST al servicio SOAP
- URL del servicio: `http://localhost:5000/ClienteService.svc`
- Método: `listarClientes()` - Obtiene la lista de clientes en formato XML

### 2. Componente Clientes (clientes.component.ts)
- Ubicación: `src/app/clientes/`
- Función: 
  - Consume el servicio SOAP
  - Muestra la respuesta XML
  - Incluye método `parsearXML()` para convertir XML a objetos JavaScript

### 3. Configuración (app.config.ts)
- Importa `HttpClientModule` para realizar peticiones HTTP
- Configura los providers necesarios

## Cómo Ejecutar el Proyecto

### 1. Ejecutar el Servicio SOAP (Backend)

```bash
cd ServicioClientesSOA
dotnet run
```

El servicio estará disponible en: `http://localhost:5000`

### 2. Ejecutar la Aplicación Angular (Frontend)

Abrir una nueva terminal:

```bash
cd ClienteAngularApp
npm install
ng serve
```

La aplicación estará disponible en: `http://localhost:4200`

## Funcionalidades Implementadas

1. **Importación de HttpClientModule**: Configurado en `app.config.ts` con `provideHttpClient()`

2. **Servicio SOAP**: 
   - Construye el envelope SOAP con la estructura correcta
   - Configura los headers necesarios (Content-Type y SOAPAction)
   - Realiza la petición POST al servicio

3. **Componente HTML**:
   - Muestra la respuesta SOAP en formato XML
   - Utiliza `<pre>` para mantener el formato del XML

4. **Parser XML**:
   - Función `parsearXML()` que convierte la respuesta XML a objetos JavaScript
   - Extrae elementos por TagName (Cliente, Id, Nombres)

## CORS

El servicio SOAP ha sido configurado con CORS para permitir peticiones desde cualquier origen, necesario para el desarrollo local.

## Estructura del SOAP Request

```xml
<soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/"
                  xmlns:tem="http://tempuri.org/">
  <soapenv:Header/>
  <soapenv:Body>
    <tem:ListarClientes/>
  </soapenv:Body>
</soapenv:Envelope>
```

## Notas Importantes

- Asegúrate de que el servicio SOAP esté ejecutándose antes de iniciar la aplicación Angular
- El puerto 5000 debe estar disponible para el servicio SOAP
- El puerto 4200 debe estar disponible para la aplicación Angular
- La aplicación está configurada para desarrollo, no para producción

## Tecnologías Utilizadas

- Angular 20.3.6
- TypeScript
- HttpClient
- RxJS (Observable)
- .NET Core (Backend SOAP Service)
- CoreWCF
