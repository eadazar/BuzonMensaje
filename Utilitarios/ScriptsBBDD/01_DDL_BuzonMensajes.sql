/*==============================================================*/
/* DBMS name:      Microsoft SQL Server 2008                    */
/* Created on:     11/09/2024 11:16:06 p. m.                    */
/*==============================================================*/

use BuzonMensaje

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('ADJUNTO') and o.name = 'FK_ADJUNTO_REFERENCE_MENSAJE')
alter table ADJUNTO
   drop constraint FK_ADJUNTO_REFERENCE_MENSAJE
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('CONTACTO') and o.name = 'FK_CONTACTO_REF_CONT__USUARIOA')
alter table CONTACTO
   drop constraint FK_CONTACTO_REF_CONT__USUARIOA
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('CONTACTO') and o.name = 'FK_CONTACTO_R_CONT_US_USUARIOA')
alter table CONTACTO
   drop constraint FK_CONTACTO_R_CONT_US_USUARIOA
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('MENSAJE') and o.name = 'FK_MENSAJE_REFERENCE_USUARIOA')
alter table MENSAJE
   drop constraint FK_MENSAJE_REFERENCE_USUARIOA
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('MENSAJEUSUARIOCC') and o.name = 'FK_MENSAJEU_REF_CC_ME_MENSAJE')
alter table MENSAJEUSUARIOCC
   drop constraint FK_MENSAJEU_REF_CC_ME_MENSAJE
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('MENSAJEUSUARIOCC') and o.name = 'FK_MENSAJEU_REF_CC_US_USUARIOA')
alter table MENSAJEUSUARIOCC
   drop constraint FK_MENSAJEU_REF_CC_US_USUARIOA
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('MENSAJEUSUARIOOCU') and o.name = 'FK_MENSAJEU_REF_OCU_M_MENSAJE')
alter table MENSAJEUSUARIOOCU
   drop constraint FK_MENSAJEU_REF_OCU_M_MENSAJE
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('MENSAJEUSUARIOOCU') and o.name = 'FK_MENSAJEU_REF_OCU_U_USUARIOA')
alter table MENSAJEUSUARIOOCU
   drop constraint FK_MENSAJEU_REF_OCU_U_USUARIOA
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('MENSAJEUSUARIOPARA') and o.name = 'FK_MENSAJEU_REF_PARA__MENSAJE')
alter table MENSAJEUSUARIOPARA
   drop constraint FK_MENSAJEU_REF_PARA__MENSAJE
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('MENSAJEUSUARIOPARA') and o.name = 'FK_MENSAJEU_REF_PARA__USUARIOA')
alter table MENSAJEUSUARIOPARA
   drop constraint FK_MENSAJEU_REF_PARA__USUARIOA
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('USUARIOAPLICACION') and o.name = 'FK_USUARIOA_REFERENCE_USUARIO')
alter table USUARIOAPLICACION
   drop constraint FK_USUARIOA_REFERENCE_USUARIO
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('USUARIOAPLICACION') and o.name = 'FK_USUARIOA_REFERENCE_APLICACI')
alter table USUARIOAPLICACION
   drop constraint FK_USUARIOA_REFERENCE_APLICACI
go

if exists (select 1
            from  sysobjects
           where  id = object_id('ADJUNTO')
            and   type = 'U')
   drop table ADJUNTO
go

if exists (select 1
            from  sysobjects
           where  id = object_id('APLICACION')
            and   type = 'U')
   drop table APLICACION
go

if exists (select 1
            from  sysobjects
           where  id = object_id('CONTACTO')
            and   type = 'U')
   drop table CONTACTO
go

if exists (select 1
            from  sysobjects
           where  id = object_id('MENSAJE')
            and   type = 'U')
   drop table MENSAJE
go

if exists (select 1
            from  sysobjects
           where  id = object_id('MENSAJEUSUARIOCC')
            and   type = 'U')
   drop table MENSAJEUSUARIOCC
go

if exists (select 1
            from  sysobjects
           where  id = object_id('MENSAJEUSUARIOOCU')
            and   type = 'U')
   drop table MENSAJEUSUARIOOCU
go

if exists (select 1
            from  sysobjects
           where  id = object_id('MENSAJEUSUARIOPARA')
            and   type = 'U')
   drop table MENSAJEUSUARIOPARA
go

if exists (select 1
            from  sysobjects
           where  id = object_id('USUARIO')
            and   type = 'U')
   drop table USUARIO
go

if exists (select 1
            from  sysobjects
           where  id = object_id('USUARIOAPLICACION')
            and   type = 'U')
   drop table USUARIOAPLICACION
go

/*==============================================================*/
/* Table: ADJUNTO                                               */
/*==============================================================*/
create table ADJUNTO (
   ID                   bigint               identity,
   MENSAJEID            bigint               not null,
   RUTA                 nvarchar(500)        not null,
   constraint PK_ADJUNTO primary key (ID)
)
go

/*==============================================================*/
/* Table: APLICACION                                            */
/*==============================================================*/
create table APLICACION (
   ID                   int                  identity,
   CODIGO               int                  not null,
   NOMBRE               nvarchar(100)        not null,
   constraint PK_APLICACION primary key (ID)
)
go

/*==============================================================*/
/* Table: CONTACTO                                              */
/*==============================================================*/
create table CONTACTO (
   ID                   int                  identity,
   USUARIOAPLICACION_USU int                  not null,
   USUARIOAPLICACION_CON int                  not null,
   constraint PK_CONTACTO primary key (ID)
)
go

/*==============================================================*/
/* Table: MENSAJE                                               */
/*==============================================================*/
create table MENSAJE (
   ID                   bigint               identity,
   USUARIOAPLICACION_DE int                  not null,
   FECHAHORA            datetime             not null,
   ASUNTO               nvarchar(500)        not null,
   CONTENIDO            nvarchar(MAX)       not null,
   constraint PK_MENSAJE primary key (ID)
)
go

/*==============================================================*/
/* Table: MENSAJEUSUARIOCC                                      */
/*==============================================================*/
create table MENSAJEUSUARIOCC (
   ID                   bigint               identity,
   USUARIOAPLICACION_CC int                  not null,
   MENSAJEID            bigint               not null,
   LEIDO                bit                  not null,
   constraint PK_MENSAJEUSUARIOCC primary key (ID)
)
go

/*==============================================================*/
/* Table: MENSAJEUSUARIOOCU                                     */
/*==============================================================*/
create table MENSAJEUSUARIOOCU (
   ID                   bigint               identity,
   USUARIOAPLICACION_OCU int                  not null,
   MENSAJEID            bigint               not null,
   LEIDO                bit                  not null,
   constraint PK_MENSAJEUSUARIOOCU primary key (ID)
)
go

/*==============================================================*/
/* Table: MENSAJEUSUARIOPARA                                    */
/*==============================================================*/
create table MENSAJEUSUARIOPARA (
   ID                   bigint               identity,
   USUARIOAPLICACION_PARA int                  not null,
   MENSAJEID            bigint               not null,
   LEIDO                bit                  not null,
   constraint PK_MENSAJEUSUARIOPARA primary key (ID)
)
go

/*==============================================================*/
/* Table: USUARIO                                               */
/*==============================================================*/
create table USUARIO (
   ID                   int                  identity,
   LOGIN                nvarchar(50)         not null,
   CLAVE                nvarchar(500)        not null,
   EMAIL                nvarchar(100)        not null,
   INTERNO				bit					 not null,
   constraint PK_USUARIO primary key nonclustered (ID)
)
go

/*==============================================================*/
/* Table: USUARIOAPLICACION                                     */
/*==============================================================*/
create table USUARIOAPLICACION (
   ID                   int                  identity,
   USUARIOID            int                  not null,
   APLICACIONID         int                  not null,
   constraint PK_USUARIOAPLICACION primary key (ID)
)
go

alter table ADJUNTO
   add constraint FK_ADJUNTO_REFERENCE_MENSAJE foreign key (MENSAJEID)
      references MENSAJE (ID)
go

alter table CONTACTO
   add constraint FK_CONTACTO_REF_CONT__USUARIOA foreign key (USUARIOAPLICACION_USU)
      references USUARIOAPLICACION (ID)
go

alter table CONTACTO
   add constraint FK_CONTACTO_R_CONT_US_USUARIOA foreign key (USUARIOAPLICACION_CON)
      references USUARIOAPLICACION (ID)
go

alter table MENSAJE
   add constraint FK_MENSAJE_REFERENCE_USUARIOA foreign key (USUARIOAPLICACION_DE)
      references USUARIOAPLICACION (ID)
go

alter table MENSAJEUSUARIOCC
   add constraint FK_MENSAJEU_REF_CC_ME_MENSAJE foreign key (MENSAJEID)
      references MENSAJE (ID)
go

alter table MENSAJEUSUARIOCC
   add constraint FK_MENSAJEU_REF_CC_US_USUARIOA foreign key (USUARIOAPLICACION_CC)
      references USUARIOAPLICACION (ID)
go

alter table MENSAJEUSUARIOOCU
   add constraint FK_MENSAJEU_REF_OCU_M_MENSAJE foreign key (MENSAJEID)
      references MENSAJE (ID)
go

alter table MENSAJEUSUARIOOCU
   add constraint FK_MENSAJEU_REF_OCU_U_USUARIOA foreign key (USUARIOAPLICACION_OCU)
      references USUARIOAPLICACION (ID)
go

alter table MENSAJEUSUARIOPARA
   add constraint FK_MENSAJEU_REF_PARA__MENSAJE foreign key (MENSAJEID)
      references MENSAJE (ID)
go

alter table MENSAJEUSUARIOPARA
   add constraint FK_MENSAJEU_REF_PARA__USUARIOA foreign key (USUARIOAPLICACION_PARA)
      references USUARIOAPLICACION (ID)
go

alter table USUARIOAPLICACION
   add constraint FK_USUARIOA_REFERENCE_USUARIO foreign key (USUARIOID)
      references USUARIO (ID)
go

alter table USUARIOAPLICACION
   add constraint FK_USUARIOA_REFERENCE_APLICACI foreign key (APLICACIONID)
      references APLICACION (ID)
go


/*==============================================================*/
/* DATOS INICIALES DE ADMINISTRACIÓN                            */
/*==============================================================*/

--- Usuario: admin
--- Email: administrador@renault.com
--- Clave: r3Nau1!@dM1n.2@ZA
--- AES Clave: F1+nIbHjILmIDF5OQPI7Suh7xnziin90WC9h8rTTXvo=
--- SHA1 Clave: 96c992bc30859f012ba08e77709fcd0e788c5d47

--- insert into USUARIO values ('admin','96c992bc30859f012ba08e77709fcd0e788c5d47','administrador@renault.com',1);

--- Clave genérica: r3naulT.2026
--- AES Clave genérica: KIurmxPtZpnuEz8SSmdgUw==
--- SHA1 Clave genérica: b8c0d9e914abcd7eec46646de578f5e08fb20f9a

insert into APLICACION values (1, 'TODAS LAS APPS');
insert into APLICACION values (2, 'R-STORE');
insert into APLICACION values (3, 'SODICAM');

go
