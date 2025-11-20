using APIQLSinhVien.Models.DTOs.GiangViens;
using APIQLSinhVien.Models.DTOs.HocKys;
using APIQLSinhVien.Models.DTOs.HocPhan;
using APIQLSinhVien.Models.DTOs.KetQuaHocTaps;
using APIQLSinhVien.Models.DTOs.Khoas;
using APIQLSinhVien.Models.DTOs.LopHocPhans;
using APIQLSinhVien.Models.DTOs.PhanQuyens;
using APIQLSinhVien.Models.DTOs.SinhViens;
using APIQLSinhVien.Models.DTOs.TaiKhoans;
using APIQLSinhVien.Models.DTOs.TietHocs;
using APIQLSinhVien.Models.Entities;
using AutoMapper;
using System;
using System.Collections.Generic;

namespace APIQLSinhVien.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            ConfigureBasicMappings();
            SinhVienProfile();
            GiangVienProfile();
            ConfigureCreateMappings();
            ConfigureUpdateMappings();
            ConfigureDetailMappings();
        }

        private void ConfigureBasicMappings()
        {
            var mappings = new Dictionary<Type, Type>
            {
                { typeof(PhanQuyen), typeof(PhanQuyenDTO) },
                { typeof(TaiKhoan), typeof(TaiKhoanDTO) },
                { typeof(SinhVien), typeof(SinhVienDTO) },
                { typeof(GiangVien), typeof(GiangVienDTO) },
                { typeof(Khoa), typeof(KhoaDTO) },
                { typeof(HocKy), typeof(HocKyDTO) },
                { typeof(LopHocPhan), typeof(LopHocPhanDTO) },
                { typeof(HocPhan), typeof(HocPhanDTO) },
                { typeof(KetQuaHocTap), typeof(KetQuaHocTapDTO) },
                { typeof(TietHoc), typeof(TietHocDTO) },
            };

            foreach (var pair in mappings)
            {
                CreateMap(pair.Key, pair.Value).ReverseMap();
            }

            CreateMap<LopHocPhan, LopHocPhanInformationDTO>()
                 .ForMember(dest => dest.TenHP, opt => opt.MapFrom(src => src.HocPhan.TenHP));

        }

        private void SinhVienProfile()
        {
            CreateMap<SinhVien, SinhVienInformationDTO>()
                .ForMember(dest => dest.TenKhoa, opt => opt.MapFrom(src => src.Khoa.TenKhoa));
            CreateMap<KetQuaHocTap, KetQuaHocTapInformationDTO>()
                .ForMember(dest => dest.TenHP, opt => opt.MapFrom(src => src.LopHocPhan.HocPhan.TenHP));
            CreateMap<KetQuaHocTap, ThoiKhoaBieuDTO>()
                .ForMember(dest => dest.TenHocPhan, opt => opt.MapFrom(src => src.LopHocPhan.HocPhan.TenHP))
                .ForMember(dest => dest.Thu, opt => opt.MapFrom(src => src.LopHocPhan.TietHoc.Thu))
                .ForMember(dest => dest.TietDau, opt => opt.MapFrom(src => src.LopHocPhan.TietHoc.TietDau))
                .ForMember(dest => dest.TietCuoi, opt => opt.MapFrom(src => src.LopHocPhan.TietHoc.TietCuoi))
                .ForMember(dest => dest.Phong, opt => opt.MapFrom(src => src.LopHocPhan.Phong))
                .ForMember(dest => dest.GiangVien, opt => opt.MapFrom(src => src.LopHocPhan.GiangVien.HoTen));
        }

        private void GiangVienProfile()
        {
            CreateMap<GiangVien, GiangVienInformationDTO>()
                .ForMember(dest => dest.TenKhoa, opt => opt.MapFrom(src => src.Khoa.TenKhoa));
            CreateMap<LopHocPhan, ThoiKhoaBieuDTO>()
                .ForMember(dest => dest.TenHocPhan, opt => opt.MapFrom(src => src.HocPhan.TenHP))
                .ForMember(dest => dest.Thu, opt => opt.MapFrom(src => src.TietHoc.Thu))
                .ForMember(dest => dest.TietDau, opt => opt.MapFrom(src => src.TietHoc.TietDau))
                .ForMember(dest => dest.TietCuoi, opt => opt.MapFrom(src => src.TietHoc.TietCuoi))
                .ForMember(dest => dest.Phong, opt => opt.MapFrom(src => src.Phong))
                .ForMember(dest => dest.GiangVien, opt => opt.MapFrom(src => src.GiangVien.HoTen));

        }

        private void ConfigureCreateMappings()
        {
            var mappings = new Dictionary<Type, Type>
            {
                { typeof(PhanQuyenCreateDTO), typeof(PhanQuyen) },
                { typeof(TaiKhoanCreateDTO), typeof(TaiKhoan) },
                { typeof(TaiKhoanLoginRegisterDTO), typeof(TaiKhoan) },
                { typeof(SinhVienCreateDTO), typeof(SinhVien) },
                { typeof(GiangVienCreateDTO), typeof(GiangVien) },
                { typeof(KhoaCreateDTO), typeof(Khoa) },
                { typeof(HocKyCreateDTO), typeof(HocKy) },
                { typeof(LopHocPhanCreateDTO), typeof(LopHocPhan) },
                { typeof(HocPhanCreateDTO), typeof(HocPhan) },
                { typeof(KetQuaHocTapCreateDTO), typeof(KetQuaHocTap) },
                { typeof(TietHocCreateDTO), typeof(TietHoc) }
            };

            foreach (var pair in mappings)
            {
                CreateMap(pair.Key, pair.Value);
            }
        }

        private void ConfigureUpdateMappings()
        {
            var mappings = new Dictionary<Type, Type>
            {
                { typeof(PhanQuyenUpdateDTO), typeof(PhanQuyen) },
                { typeof(TaiKhoanUpdateDTO), typeof(TaiKhoan) },
                { typeof(SinhVienUpdateDTO), typeof(SinhVien) },
                { typeof(GiangVienUpdateDTO), typeof(GiangVien) },
                { typeof(KhoaUpdateDTO), typeof(Khoa) },
                { typeof(HocKyUpdateDTO), typeof(HocKy) },
                { typeof(HocPhanUpdateDTO), typeof(HocPhan) },
                { typeof(KetQuaHocTapUpdateDTO), typeof(KetQuaHocTap) },
                { typeof(TietHocUpdateDTO), typeof(TietHoc) },
                { typeof(LopHocPhanUpdateDTO), typeof(LopHocPhan) }
            };

            foreach (var pair in mappings)
            {
                CreateMap(pair.Key, pair.Value);
            }
        }

        private void ConfigureDetailMappings()
        {
            CreateMap<PhanQuyen, PhanQuyenDetailDTO>()
                .ForMember(dest => dest.taiKhoans, opt => opt.MapFrom(src => src.TaiKhoans));

            CreateMap<TaiKhoan, TaiKhoanDetailDTO>()
                .ForMember(dest => dest.PhanQuyen, opt => opt.MapFrom(src => src.PhanQuyen))
                .ForMember(dest => dest.SinhVien, opt => opt.MapFrom(src => src.SinhVien))
                .ForMember(dest => dest.GiangVien, opt => opt.MapFrom(src => src.GiangVien));

            CreateMap<SinhVien, SinhVienDetailDTO>()
                .ForMember(dest => dest.TaiKhoan, opt => opt.MapFrom(src => src.TaiKhoan))
                .ForMember(dest => dest.Khoa, opt => opt.MapFrom(src => src.Khoa))
                .ForMember(dest => dest.KetQuaHocTaps, opt => opt.MapFrom(src => src.KetQuaHocTaps));

            CreateMap<GiangVien, GiangVienDetailDTO>()
                .ForMember(dest => dest.TaiKhoan, opt => opt.MapFrom(src => src.TaiKhoan))
                .ForMember(dest => dest.Khoa, opt => opt.MapFrom(src => src.Khoa))
                .ForMember(dest => dest.LopHocPhans, opt => opt.MapFrom(src => src.LopHocPhans));

            CreateMap<Khoa, KhoaDetailDTO>()
                .ForMember(dest => dest.SinhViens, opt => opt.MapFrom(src => src.SinhViens))
                .ForMember(dest => dest.GiangViens, opt => opt.MapFrom(src => src.GiangViens))
                .ForMember(dest => dest.HocPhans, opt => opt.MapFrom(src => src.HocPhans));

            CreateMap<HocKy, HocKyDetailDTO>()
                .ForMember(dest => dest.LopHocPhans, opt => opt.MapFrom(src => src.LopHocPhans));

            CreateMap<LopHocPhan, LopHocPhanDetailDTO>()
                .ForMember(dest => dest.GiangVien, opt => opt.MapFrom(src => src.GiangVien))
                .ForMember(dest => dest.HocKy, opt => opt.MapFrom(src => src.HocKy))
                .ForMember(dest => dest.HocPhan, opt => opt.MapFrom(src => src.HocPhan))
                .ForMember(dest => dest.KetQuaHocTaps, opt => opt.MapFrom(src => src.KetQuaHocTaps));

            CreateMap<HocPhan, HocPhanDetailDTO>()
                .ForMember(dest => dest.LopHocPhans, opt => opt.MapFrom(src => src.LopHocPhans));

            CreateMap<KetQuaHocTap, KetQuaHocTapDetailDTO>()
                .ForMember(dest => dest.SinhVien, opt => opt.MapFrom(src => src.SinhVien))
                .ForMember(dest => dest.LopHocPhan, opt => opt.MapFrom(src => src.LopHocPhan));

            CreateMap<TietHoc, TietHocDetailDTO>()
                .ForMember(dest => dest.LopHocPhans, opt => opt.MapFrom(src => src.LopHocPhans));
        }
    }
}
