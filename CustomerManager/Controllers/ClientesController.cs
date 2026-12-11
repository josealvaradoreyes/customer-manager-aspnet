using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using CustomerManager.Data;
using CustomerManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CustomerManager.Controllers;

public class ClientesController : Controller
{
    private readonly AppDbContext _context;

    public ClientesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Clientes
    public async Task<IActionResult> Index()
    {
        var clientes = await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Apellido1).ThenBy(c => c.Apellido2).ThenBy(c => c.Nombre)
            .ToListAsync();
        return View(clientes);
    }

    // GET: /Clientes/Details/101110111
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var cliente = await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Cedula == id);
        return cliente is null ? NotFound() : View(cliente);
    }

    // GET: /Clientes/Create
    public IActionResult Create() => View();

    // POST: /Clientes/CreateAjax  (llamado con fetch desde la vista Create)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAjax([FromBody] Cliente cliente)
    {
        if (!ModelState.IsValid)
        {
            var errores = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m));
            return BadRequest(new { ok = false, mensaje = string.Join(" ", errores) });
        }

        if (await _context.Clientes.AnyAsync(c => c.Cedula == cliente.Cedula))
        {
            return Conflict(new { ok = false, mensaje = $"Ya existe un cliente con la cédula {cliente.Cedula}." });
        }

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return Ok(new { ok = true, mensaje = "Cliente guardado correctamente." });
    }

    // GET: /Clientes/Edit/101110111
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var cliente = await _context.Clientes.FindAsync(id);
        return cliente is null ? NotFound() : View(cliente);
    }

    // POST: /Clientes/Edit/101110111
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Cedula,Nombre,Apellido1,Apellido2")] Cliente cliente)
    {
        if (id != cliente.Cedula) return NotFound();
        if (!ModelState.IsValid) return View(cliente);

        try
        {
            _context.Update(cliente);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ClienteExiste(cliente.Cedula)) return NotFound();
            throw;
        }

        TempData["Mensaje"] = "Cliente actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Clientes/Delete/101110111
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var cliente = await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Cedula == id);
        return cliente is null ? NotFound() : View(cliente);
    }

    // POST: /Clientes/Delete/101110111
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int cedula)
    {
        var cliente = await _context.Clientes.FindAsync(cedula);
        if (cliente is not null)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "Cliente eliminado.";
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: /Clientes/ExportarXml  -> descarga clientes_YYYYMMDD.xml
    public async Task<IActionResult> ExportarXml()
    {
        var clientes = await _context.Clientes.AsNoTracking().OrderBy(c => c.Cedula).ToListAsync();

        var documento = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("Clientes",
                clientes.Select(c => new XElement("Cliente",
                    new XElement("Cedula", c.Cedula),
                    new XElement("Nombre", c.Nombre),
                    new XElement("Apellido1", c.Apellido1),
                    new XElement("Apellido2", c.Apellido2)))));

        var contenido = documento.Declaration + Environment.NewLine + documento.ToString();
        return File(Encoding.UTF8.GetBytes(contenido), "application/xml", $"clientes_{DateTime.Now:yyyyMMdd}.xml");
    }

    // GET: /Clientes/ExportarJson  -> descarga clientes_YYYYMMDD.json
    public async Task<IActionResult> ExportarJson()
    {
        var clientes = await _context.Clientes.AsNoTracking().OrderBy(c => c.Cedula).ToListAsync();

        var json = JsonSerializer.Serialize(clientes, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping // conserva tildes legibles
        });
        return File(Encoding.UTF8.GetBytes(json), "application/json", $"clientes_{DateTime.Now:yyyyMMdd}.json");
    }

    private Task<bool> ClienteExiste(int cedula) => _context.Clientes.AnyAsync(c => c.Cedula == cedula);
}
