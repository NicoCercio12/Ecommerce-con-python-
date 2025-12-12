from fastapi import FastAPI, Depends
from sqlalchemy.orm import Session

from database import engine, get_db, Base
import models, schemas, crud

app = FastAPI()

# Crear tablas
Base.metadata.create_all(bind=engine)


# ========= USUARIOS =========
@app.post("/usuarios/", response_model=schemas.Usuario)
def crear_usuario(usuario: schemas.UsuarioCreate, db: Session = Depends(get_db)):
    return crud.crear_usuario(db, usuario)

@app.get("/usuarios/", response_model=list[schemas.Usuario])
def listar_usuarios(db: Session = Depends(get_db)):
    return crud.obtener_usuarios(db)


# ========= CATEGORÍAS =========
@app.post("/categorias/", response_model=schemas.Categoria)
def crear_categoria(cat: schemas.CategoriaCreate, db: Session = Depends(get_db)):
    return crud.crear_categoria(db, cat)

@app.get("/categorias/", response_model=list[schemas.Categoria])
def listar_categorias(db: Session = Depends(get_db)):
    return crud.obtener_categorias(db)


# ========= PRODUCTOS =========
@app.post("/productos/", response_model=schemas.Producto)
def crear_producto(prod: schemas.ProductoCreate, db: Session = Depends(get_db)):
    return crud.crear_producto(db, prod)

@app.get("/productos/", response_model=list[schemas.Producto])
def listar_productos(db: Session = Depends(get_db)):
    return crud.obtener_productos(db)
