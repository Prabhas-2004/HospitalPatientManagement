using HospitalAppManagement.Repositories;
using HospitalAppointmentAPI.Helpers;
using HospitalAppointmentAPI.Interfaces;
using HospitalAppointmentAPI.Repositories;
using HospitalAppointmentAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<DbHelper>();
builder.Services.AddControllers();
builder.Services.AddScoped<IPatientRepository,PatientRepository>();
builder.Services.AddScoped<PatientService>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<DoctorService>();
builder.Services.AddScoped<IAppointmentRepository,AppointmentRepository>();
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<IReportRepository,ReportRepository>();
builder.Services.AddScoped<ReportService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
