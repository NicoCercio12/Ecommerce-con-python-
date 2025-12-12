from sqlalchemy.orm import Session
import models, schemas

# =============================
# USUARIOS
# =============================
def crear_usuario(db: Session, usuario: schemas.UsuarioCreate):
    nuevo = models.Usuario(
        nombre=usuario.nombre,
        email=usuario.email
    )
    db.add(nuevo)
    db.commit()
    db.refresh(nuevo)
    return nuevo

def obtener_usuarios(db: Session):
    return db.query(models.Usuario).all()


# =============================
# CATEGORIAS
# =============================
def crear_categoria(db: Session, categoria: schemas.CategoriaCreate):
    nueva = models.Categoria(nombre=categoria.nombre)
    db.add(nueva)
    db.commit()
    db.refresh(nueva)
    return nueva

def obtener_categorias(db: Session):
    return db.query(models.Categoria).all()


# =============================
# PRODUCTOS
# =============================
def crear_producto(db: Session, producto: schemas.ProductoCreate):
    nuevo = models.Producto(
        nombre=producto.nombre,
        precio=producto.precio,
        categoria_id=producto.categoria_id
    )
    db.add(nuevo)
    db.commit()
    db.refresh(nuevo)
    return nuevo

def obtener_productos(db: Session):
    return db.query(models.Producto).all()
