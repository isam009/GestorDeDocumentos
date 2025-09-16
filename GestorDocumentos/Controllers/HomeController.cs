using GestorDocumentos.Data;
using GestorDocumentos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using Microsoft.AspNetCore.Hosting;

namespace GestorDocumentos.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        private readonly IWebHostEnvironment _env; // Agregar este campo

        public HomeController(ApplicationDbContext contexto, IWebHostEnvironment env) // Modificar constructor
        {
            _contexto = contexto;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            var totalRegistros = await _contexto.Cliente.CountAsync();
            var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)pageSize);

            var clientes = await _contexto.Cliente
                                    .OrderBy(c => c.IdCliente)
                                    .Skip((page - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToListAsync();

            ViewBag.Page = page;
            ViewBag.TotalPaginas = totalPaginas;

            return View(clientes);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            var DocumentoClienteVM = new DocumentoClienteViewModel();
            return View(DocumentoClienteVM);            
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(DocumentoClienteViewModel vm)
        {
            // Validar que se haya subido un archivo    
            if (ModelState.IsValid)
            {
                // Guardamos cliente primero
                _contexto.Cliente.Add(vm.Cliente);
                await _contexto.SaveChangesAsync();

                // Guardamos archivo
                if (vm.ArchivoPdf != null && vm.ArchivoPdf.Length > 0)
                {
                    if (vm.ArchivoPdf.ContentType != "application/pdf")
                    {
                        ModelState.AddModelError("ArchivoPdf", "Solo se permiten archivos PDF.");
                        return View(vm);
                    }

                    var uploads = Path.Combine(_env.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploads);

                    var fileName = Guid.NewGuid() + Path.GetExtension(vm.ArchivoPdf.FileName);
                    var filePath = Path.Combine(uploads, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await vm.ArchivoPdf.CopyToAsync(stream);
                    }

                    vm.Documento.IdCliente = vm.Cliente.IdCliente;
                    vm.Documento.NombreDocumento = vm.ArchivoPdf.FileName;
                    vm.Documento.TipoDocumento = vm.ArchivoPdf.ContentType;
                    vm.Documento.RutaArchivo = "/uploads/" + fileName;
                    vm.Documento.FechaCreacion = DateTime.Now;

                    _contexto.Documentos.Add(vm.Documento);
                    await _contexto.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }                                                            
            }
            // Si el modelo no es válido, regresar la vista con el modelo para mostrar errores
            return View(vm);
        }

        [HttpGet]
        public IActionResult Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var DocumentoClienteVM = new DocumentoClienteViewModel();
            DocumentoClienteVM.Cliente = _contexto.Cliente.FirstOrDefault(c => c.IdCliente == id)!;
            DocumentoClienteVM.Documento = _contexto.Documentos.FirstOrDefault(d => d.IdCliente == id)!;
            return View(DocumentoClienteVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(DocumentoClienteViewModel vm)
        {
            if (ModelState.IsValid)
            {
                _contexto.Update(vm.Cliente);
                await _contexto.SaveChangesAsync();

                // Guardamos archivo
                if (vm.ArchivoPdf != null && vm.ArchivoPdf.Length > 0)
                {
                    if (vm.ArchivoPdf.ContentType != "application/pdf")
                    {
                        ModelState.AddModelError("ArchivoPdf", "Solo se permiten archivos PDF.");
                        return View(vm);
                    }

                    var uploads = Path.Combine(_env.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploads);

                    var fileName = Guid.NewGuid() + Path.GetExtension(vm.ArchivoPdf.FileName);
                    var filePath = Path.Combine(uploads, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await vm.ArchivoPdf.CopyToAsync(stream);
                    }

                    vm.Documento.IdCliente = vm.Cliente.IdCliente;
                    vm.Documento.NombreDocumento = vm.ArchivoPdf.FileName;
                    vm.Documento.TipoDocumento = vm.ArchivoPdf.ContentType;
                    vm.Documento.RutaArchivo = "/uploads/" + fileName;
                    vm.Documento.FechaCreacion = DateTime.Now;

                    _contexto.Documentos.Add(vm.Documento);
                    await _contexto.SaveChangesAsync();                    
                }
                return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }


        [HttpGet]
        public IActionResult Detalle(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var DocumentoClienteVM = new DocumentoClienteViewModel();
            DocumentoClienteVM.Cliente = _contexto.Cliente.FirstOrDefault(c => c.IdCliente == id)!;
            DocumentoClienteVM.Documento = _contexto.Documentos.FirstOrDefault(d => d.IdCliente == id)!;
            return View(DocumentoClienteVM);                       
        }

        [HttpGet]
        public IActionResult Borrar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var DocumentoClienteVM = new DocumentoClienteViewModel();
            DocumentoClienteVM.Cliente = _contexto.Cliente.FirstOrDefault(c => c.IdCliente == id)!;
            DocumentoClienteVM.Documento = _contexto.Documentos.FirstOrDefault(d => d.IdCliente == id)!;
            return View(DocumentoClienteVM);
        }

        [HttpPost, ActionName("Borrar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BorrarContacto(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //Buscar cliente
            var DocumentoClienteVM = new DocumentoClienteViewModel();
            DocumentoClienteVM.Cliente = _contexto.Cliente.FirstOrDefault(c => c.IdCliente == id)!;
            if (DocumentoClienteVM.Cliente == null)
            {
                return View(DocumentoClienteVM);
            }
            //Borrando cliente
            _contexto.Cliente.Remove(DocumentoClienteVM.Cliente);
            await _contexto.SaveChangesAsync();

            //Borrando documento
            DocumentoClienteVM.Documento = _contexto.Documentos.FirstOrDefault(d => d.IdCliente == id)!;
            if (DocumentoClienteVM.Documento != null)
            {
                _contexto.Documentos.Remove(DocumentoClienteVM.Documento);
                await _contexto.SaveChangesAsync();
            }
                        
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> VerDocumentos(int? id)
        {
            if (id == null) {
                return NotFound();
            }            

            return View(await _contexto.Documentos.Where(d => d.IdCliente == id).ToListAsync());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
