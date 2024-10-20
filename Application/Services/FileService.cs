using Application.Helper.QueryObject;
using Application.Interface;
using AutoMapper;
using Domains.DTO;
using InfraStructure.DBContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class FileService : IFileService
    {
        private readonly ApplicationDBContextcs _context;
        private readonly IMapper _mapper;

        public FileService(ApplicationDBContextcs context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

       /* public Task<List<ClassQueryObject>> GetAll(ClassQueryObject query)
        {
            var classes = _context.classes
                .Where(x => x.IsDeleted == false)
                .OrderByDescending(x => x.Id).AsQueryable();


            if (!string.IsNullOrWhiteSpace(query.NameClass))
            {
                classes = classes.Where(x => x.NameClass.Contains(query.NameClass));
            }
            if (query.startdate.HasValue)
            {
                classes = classes.Where(x => x.startdate >= query.startdate.Value);
            }
            if (query.enddate.HasValue)
            {
                classes = classes.Where(x => x.enddate <= query.enddate.Value);
            }
            if (!string.IsNullOrWhiteSpace(query.Endpoint))
            {
                classes = classes.Where(x => x.Endpoint.Contains(query.Endpoint));
            }
            if (query.Timestamp.HasValue)
            {
                classes = classes.Where(x => x.Timestamp >= query.Timestamp.Value);
            }
            return _mapper.Map<List<ClassUpdateDTO>>(classes);

        }*/
    }
}
