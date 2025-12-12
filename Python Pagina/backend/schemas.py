from pydantic import BaseModel

# ===================
# USUARIOS
# ===================
class UsuarioBase(BaseModel):
    nombre: str
    email: str

class UsuarioCreate(UsuarioBase):
    pass

class Usuario(UsuarioBase):
    id: int

    class Config:
        orm_mode = True


# ===================
# CATEGORIAS
# ===================
class CategoriaBase(BaseModel):
    nombre: str

class CategoriaCreate(CategoriaBase):
    pass

class Categoria(CategoriaBase):
    id: int

    class Config:
        orm_mode = True


# ===================
# PRODUCTOS
# ===================
class ProductoBase(BaseModel):
    nombre: str
    precio: float
    categoria_id: int | None = None

class ProductoCreate(ProductoBase):
    pass

class Producto(ProductoBase):
    id: int

    class Config:
        orm_mode = True
