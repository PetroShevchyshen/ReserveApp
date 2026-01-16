using Microsoft.EntityFrameworkCore;

namespace Reserve.DAL;

public class ReserveContext(DbContextOptions<ReserveContext> options) : DbContext(options)
{

}

