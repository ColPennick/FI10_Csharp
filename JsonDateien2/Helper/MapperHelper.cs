using JsonDateien2.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JsonDateien2.Helper
{
    public static class MapperHelper
    {
        public static UselessFact Map(UselessFactDto dto)
        {
            UselessFact model = new UselessFact();
            model.Text = dto.Text;

            return model;
        }
    }
}
