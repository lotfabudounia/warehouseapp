using Microsoft.EntityFrameworkCore.Migrations;

namespace Stocks.Services.Migrations
{
    public partial class FixremoveRequiredInDuration01 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // حذف الفيو بطريقة صحيحة
            migrationBuilder.Sql(@"
                IF OBJECT_ID('STP_ST_VW', 'V') IS NOT NULL
                    DROP VIEW STP_ST_VW;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // إعادة إنشاء الفيو بالكامل
            migrationBuilder.Sql(@"
                CREATE VIEW STP_ST_VW AS
                SELECT
                    PRNT_ST_ID,
                    EXTRNL_ST_TYP_ID,
                    STP_PRISN_ID,
                    CD,
                    TYP,
                    NM_A,
                    NM_L,
                    DESC_A,
                    DESC_L,
                    LVL,
                    PHNE_INCHRG_TTL,
                    PHNE_INCHRG_NM,
                    MBL_NO,
                    FX_NO,
                    PHNE_NO,
                    STP_ST_ID,
                    CRT_USR,
                    UPDT_USR,
                    CRT_DATE,
                    UPDT_DATE,
                    STMP,
                    SEC_UNT_ID,
                    COMMRL_RGSTR,
                    HR_MJR_ST_ID,
                    MC_CD,
                    VSBL,
                    H_KEY,
                    STP_PRISN_MAP,
                    Name_old,
                    Name_new,
                    SortOrder,
                    RegionID,
                    SiteClass,
                    HRVacationType,
                    Field,
                    SiteType,
                    KAMEL_PRISN_ID,
                    managerId
                FROM Irteqaa.dbo.STP_ST;
            ");
        }
    }
}
