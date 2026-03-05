using IPB2.EFCore.Database.AppDbContextModels;
using Newtonsoft.Json;
using System;

var json = File.ReadAllText("Snakes.json");
var item = JsonConvert.DeserializeObject<Snakes>(json);

using (var dbcontext = new AppDbContext())
{
    var entityList = item.Tbl_Snake.Select(x => new TblSnake
    {
        Id = x.Id,
        Mmname = x.MMName,
        EngName = x.EngName,
        Detail = x.Detail,
        IsPoison = x.IsPoison,
        IsDanger = x.IsDanger
    }).ToList();

    await dbcontext.TblSnakes.AddRangeAsync(entityList);
    await dbcontext.SaveChangesAsync();
}



public class Snakes
{
    public Snake[] Tbl_Snake { get; set; }
}

public class Snake
{
    public int Id { get; set; }
    public string MMName { get; set; }
    public string EngName { get; set; }
    public string Detail { get; set; }
    public string IsPoison { get; set; }
    public string IsDanger { get; set; }
}
