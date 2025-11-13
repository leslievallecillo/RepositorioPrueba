<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="CatalogoCliente.aspx.cs" Inherits="Optica.Formularios.CatalogoCliente" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Catálogo de Clientes - Óptica 20/20</title>
    <link href="../Style/StyleSheet1.css" rel="stylesheet" type="text/css" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta name="description" content="Catálogo de productos ópticos - Óptica 20/20" />
</head>
<body>
    <form id="form1" runat="server">
        <header class="encabezado">
            <div class="contenedor contenedor-encabezado">

                <div class="logo">
                    <img src="https://i.postimg.cc/3R3WcxSb/565834681-122104982919051438-2227136986678388589-n.jpg" alt="Logo Óptica 20/20" width="150" height="80" />
                </div>
                <nav class="navegacion-principal">
                    <button type="button" class="boton-navegacion" data-destino="inicio">Inicio</button>
                    <button type="button" class="boton-navegacion" data-destino="productos">Productos</button>
                    <button type="button" class="boton-navegacion" data-destino="promociones">Promociones</button>
                    <button type="button" class="boton-navegacion" data-destino="servicios">Servicios</button>
                    <button type="button" class="boton-navegacion" data-destino="nosotros">Nosotros</button>
                    <button type="button" class="boton-navegacion" data-destino="contacto">Contacto</button>
                    <button type="button" class="boton-navegacion boton-iniciar-sesion" onclick="redirigirLogin()">Iniciar Sesión</button>
                </nav>
            </div>
        </header>

        <section id="inicio" class="banner-bienvenida">
            <div class="contenedor">
                <h1>Bienvenidos a la Óptica 20/20</h1>
                <p>Tu visión es nuestra prioridad</p>
            </div>
        </section>

        <section id="productos" class="seccion-productos">
            <div class="contenedor">
                <h2 class="titulo-seccion">Los más destacados</h2>
                <div class="contenedor-carrusel">
                    <div class="carrusel-wrapper">
                        <button type="button" class="boton-carrusel boton-anterior" aria-label="Productos anteriores">‹</button>
                        <div class="carrusel">
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/fTVQDQ1t/482227101-1225782765688346-4806162349532487136-n.jpg" alt="Gafas de sol elegantes" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Modelo Elegante</h3>
                                    <p>Diseño sofisticado y contemporáneo</p>
                                    <p class="precio-producto">1,250 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/QxFZhZvT/482248740-1223813572551932-6722378466185511964-n.jpg" alt="Lentes de contacto premium" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Estilo Moderno</h3>
                                    <p>Combinación perfecta de estilo y funcionalidad</p>
                                    <p class="precio-producto">950 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/281NrNgL/482356989-1223813462551943-7479586171370107020-n.jpg" alt="Armazón moderno" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Clásico Renovado</h3>
                                    <p>Elegancia atemporal con toques actuales</p>
                                    <p class="precio-producto">1,100 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/vH4wbwCn/483495198-1226320645634558-860129064186916301-n.jpg" alt="Gafas deportivas" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Línea Deportiva</h3>
                                    <p>Resistencia y comodidad para el día a día</p>
                                    <p class="precio-producto">1,350 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/FsYXNXwV/483544623-1226320878967868-8400093132161779239-n.jpg" alt="Lentes progresivos" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Colección Profesional</h3>
                                    <p>Calidad superior para exigentes</p>
                                    <p class="precio-producto">1,480 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/SNnbkbHG/483585756-1226320725634550-8862451075328906735-n.jpg" alt="Armazón clásico" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Edición Exclusiva</h3>
                                    <p>Diseños únicos y limitados</p>
                                    <p class="precio-producto">1,500 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/zXyY8Y4j/483644632-1226320668967889-7830895286049002351-n.jpg" alt="Gafas de lectura" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Línea Juvenil</h3>
                                    <p>Estilo fresco y contemporáneo</p>
                                    <p class="precio-producto">850 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/8P7gNgxt/483689313-1226320655634557-2636047504425909700-n.jpg" alt="Lentes fotocromáticos" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Serie Premium</h3>
                                    <p>Materiales de primera calidad</p>
                                    <p class="precio-producto">1,420 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/9FDHCHsN/483750862-1226320618967894-3712141176161226576-n.jpg" alt="Gafas de sol polarizadas" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Estilo Urbano</h3>
                                    <p>Perfecto para la vida en la ciudad</p>
                                    <p class="precio-producto">1,150 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/pX3bd1tZ/483756760-1226320638967892-829219867726579543-n.jpg" alt="Armazón delgado" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Diseño Minimalista</h3>
                                    <p>Simplicidad y elegancia</p>
                                    <p class="precio-producto">980 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/WbxL4fP7/483881154-1226320675634555-6463586443229687539-n.jpg" alt="Gafas de diseño exclusivo" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Colección Especial</h3>
                                    <p>Diseños únicos y sofisticados</p>
                                    <p class="precio-producto">1,320 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/m2Kfr6Gd/484086818-1226320658967890-7147918652393669857-n.jpg" alt="Lentes avanzados" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Tecnología Avanzada</h3>
                                    <p>Innovación en cada detalle</p>
                                    <p class="precio-producto">1,450 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/TYBMPHXs/484391365-1226320855634537-440404630056424173-n.jpg" alt="Armazón premium" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Línea Premium</h3>
                                    <p>Excelencia en materiales y diseño</p>
                                    <p class="precio-producto">1,380 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/CL9TK6VX/484827014-1228233862109903-7275058775321645130-n.jpg" alt="Gafas exclusivas" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Edición Limitada</h3>
                                    <p>Exclusividad y distinción</p>
                                    <p class="precio-producto">1,490 C$</p>
                                </div>
                            </div>
                        </div>
                        <button type="button" class="boton-carrusel boton-siguiente" aria-label="Productos siguientes">›</button>
                    </div>
                    <div class="contenedor-barra-carrusel">
                        <div class="barra-carrusel">
                            <div class="indicador-barra-carrusel"></div>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <section id="promociones" class="seccion-productos">
            <div class="contenedor">
                <h2 class="titulo-seccion">Promociones Especiales</h2>
                <div class="contenedor-carrusel">
                    <div class="carrusel-wrapper">
                        <button type="button" class="boton-carrusel boton-anterior" aria-label="Promociones anteriores">‹</button>
                        <div class="carrusel">
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/fL7T7QMS/Imagen-de-Whats-App-2025-10-14-a-las-19-13-12-6459ea72.jpg" alt="Promoción 2x1 en Lentes" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>25% de Descuento</h3>
                                    <p>Oferta por tiempo limitado</p>
                                    <p class="precio-producto">¡Aprovecha!</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/rmGFG2qd/Imagen-de-Whats-App-2025-10-14-a-las-19-13-12-6e87722e.jpg" alt="Promoción 50% de descuento" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Octubre de Descuentos</h3>
                                    <p>25% OFF en lentes transitions</p>
                                    <p class="precio-producto">¡No te lo pierdas!</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/tTdCdG9Y/Imagen-de-Whats-App-2025-10-14-a-las-19-13-12-96917001.jpg" alt="Promoción lentes antireflejantes" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Lentes Antireflejantes</h3>
                                    <p>Incluidos sin costo extra</p>
                                    <p class="precio-producto">Oferta Especial</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/xCGTGV9q/Imagen-de-Whats-App-2025-10-14-a-las-19-13-13-2c6befc7.jpg" alt="Promoción armazón + lentes" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Armazón + Lentes</h3>
                                    <p>Paquete completo con descuento</p>
                                    <p class="precio-producto">Promoción Única</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/63V5VxBL/Imagen-de-Whats-App-2025-10-14-a-las-19-13-13-377fd2ae.jpg" alt="Promoción descuento flash" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Agenda tu cita!!</h3>
                                    <p>Aros y Lentes de calidad</p>
                                    <p class="precio-producto">Oferta especial</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/4dvNvRXp/Imagen-de-Whats-App-2025-10-14-a-las-19-13-13-3d051c04.jpg" alt="Promoción oferta especial" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Oferta Especial</h3>
                                    <p>Promoción única en el año</p>
                                    <p class="precio-producto">¡Aprovecha!</p>
                                </div>
                            </div>
                        </div>
                        <button type="button" class="boton-carrusel boton-siguiente" aria-label="Promociones siguientes">›</button>
                    </div>
                    <div class="contenedor-barra-carrusel">
                        <div class="barra-carrusel">
                            <div class="indicador-barra-carrusel"></div>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <section id="otros-productos" class="seccion-productos">
            <div class="contenedor">
                <h2 class="titulo-seccion">Otros Productos</h2>
                <div class="contenedor-carrusel">
                    <div class="carrusel-wrapper">
                        <button type="button" class="boton-carrusel boton-anterior" aria-label="Productos anteriores">‹</button>
                        <div class="carrusel">
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/8P29GJhK/482245018-1227572832176006-1185012952606077339-n.jpg" alt="Estuches protectores" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Estuches Protectores</h3>
                                    <p>Protección para tus lentes</p>
                                    <p class="precio-producto">100 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/jdpmTwz8/484651026-1227572695509353-2697301033878687274-n.jpg" alt="Paños de limpieza" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Estuches Protectores</h3>
                                    <p>Protección para tus lentes</p>
                                    <p class="precio-producto">80 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/GhWVR8kq/486634760-9319761944797255-6559080241553875123-n.jpg" alt="Líquidos limpiadores" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Cordones de goma</h3>
                                    <p>Accesorios duraderos</p>
                                    <p class="precio-producto">120 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/8PJ9xBr2/486687753-9319761901463926-3473734583352377489-n.jpg" alt="Repuestos y accesorios" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Lens Cleaner 50 ml</h3>
                                    <p>Limpieza profunda y segura</p>
                                    <p class="precio-producto">60 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/xTzp6fWR/487395781-9319761884797261-4733334968885936139-n.jpg" alt="Kits de mantenimiento" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Paños ANTI-FOG</h3>
                                    <p>Cuidado completo para tus lentes</p>
                                    <p class="precio-producto">60 C$</p>
                                </div>
                            </div>
                            <div class="item-carrusel">
                                <img src="https://i.postimg.cc/SNM1gSwd/487519953-9319761938130589-1020548120835486089-n.jpg" alt="Accesorios especializados" class="imagen-producto" width="300" height="200" />
                                <div class="info-producto">
                                    <h3>Retenedores de gomas</h3>
                                    <p>Soluciones específicas para necesidades visuales</p>
                                    <p class="precio-producto">160 C$</p>
                                </div>
                            </div>
                        </div>
                        <button type="button" class="boton-carrusel boton-siguiente" aria-label="Productos siguientes">›</button>
                    </div>
                    <div class="contenedor-barra-carrusel">
                        <div class="barra-carrusel">
                            <div class="indicador-barra-carrusel"></div>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <section id="servicios" class="seccion-servicios">
            <div class="contenedor">
                <h2 class="titulo-seccion">Nuestros Servicios</h2>
                <div class="contenedor-servicios">
                    <div class="item-servicio">
                        <h3>Exámenes de Cortesía</h3>
                        <p>Evaluaciones visuales completas sin costo adicional con cualquier compra. Realizadas por profesionales certificados.</p>
                    </div>
                    <div class="item-servicio">
                        <h3>Garantías Extendidas</h3>
                        <p>Todos nuestros productos incluyen garantía contra defectos de fabricación.</p>
                    </div>
                    <div class="item-servicio">
                        <h3>Reparaciones Especializadas</h3>
                        <p>Servicio técnico para reparación de armazones, cambio de cristales, ajustes y mantenimiento preventivo de tus lentes.</p>
                    </div>
                </div>
            </div>
        </section>

        <section id="nosotros" class="seccion-nosotros">
            <div class="contenedor">
                <h2 class="titulo-seccion">Sobre Nosotros</h2>
                <div class="contenedor-nosotros">
                    <div class="item-nosotros">
                        <h3>Misión</h3>
                        <p>Mejorar la calidad de vida mediante soluciones visuales integrales y atención personalizada.</p>
                    </div>
                    <div class="item-nosotros">
                        <h3>Visión</h3>
                        <p>Ser líderes en innovación óptica y servicio excepcional en nuestra comunidad.</p>
                    </div>
                    <div class="item-nosotros">
                        <h3>Compromiso</h3>
                        <p>Calidad garantizada en cada producto y atención dedicada a cada cliente.</p>
                    </div>
                </div>
            </div>
        </section>

        <section id="contacto" class="seccion-contacto">
            <div class="contenedor contenedor-contacto">
                <div class="info-contacto">
                    <h3>Contacto</h3>
                    <ul class="lista-contacto">
                        <li>Teléfono: (505) 2233-4455</li>
                        <li>WhatsApp: (505) 8877-6655</li>
                        <li>Email: info@optica2020.com</li>
                    </ul>
                </div>
                <div class="info-contacto">
                    <h3>Dirección</h3>
                    <p>Av. Principal #123<br />Colonia Centro<br />Managua, Nicaragua</p>
                </div>
                <div class="info-contacto">
                    <h3>Horarios</h3>
                    <p>Lunes a Viernes: 8:00 AM - 6:00 PM<br />Sábados: 8:00 AM - 2:00 PM<br />Domingos: Cerrado</p>
                </div>
                <div class="info-contacto">
                    <h3>Redes Sociales</h3>
                    <a href="https://facebook.com/optica2020" class="boton-red-social" target="_blank" rel="noopener noreferrer">Facebook</a>
                    <a href="https://instagram.com/optica2020" class="boton-red-social" target="_blank" rel="noopener noreferrer">Instagram</a>
                    <a href="https://twitter.com/optica2020" class="boton-red-social" target="_blank" rel="noopener noreferrer">Twitter</a>
                </div>
            </div>
        </section>

        <div id="modal-imagen" class="modal-imagen">
            <div class="modal-contenido">
                <button type="button" class="cerrar-modal" aria-label="Cerrar modal">&times;</button>
                <img id="modal-imagen-ampliada" class="modal-imagen-ampliada" alt="Imagen ampliada" />
                <div class="controles-modal">
                    <button type="button" class="boton-modal boton-modal-anterior" aria-label="Imagen anterior">‹</button>
                    <button type="button" class="boton-modal boton-modal-siguiente" aria-label="Imagen siguiente">›</button>
                </div>
            </div>
        </div>

        <div class="boton-whatsapp">
            <svg width="30" height="30" viewBox="0 0 24 24" fill="white">
                <path d="M17.472 14.382c-.297-.149-1.758-.867-2.03-.967-.273-.099-.471-.148-.67.15-.197.297-.767.966-.94 1.164-.173.199-.347.223-.644.075-.297-.15-1.255-.463-2.39-1.475-.883-.788-1.48-1.761-1.653-2.059-.173-.297-.018-.458.13-.606.134-.133.298-.347.446-.52.149-.174.198-.298.298-.497.099-.198.05-.371-.025-.52-.075-.149-.669-1.612-.916-2.207-.242-.579-.487-.5-.669-.51-.173-.008-.371-.01-.57-.01-.198 0-.52.074-.792.372-.272.297-1.04 1.016-1.04 2.479 0 1.462 1.065 2.875 1.213 3.074.149.198 2.096 3.2 5.077 4.487.709.306 1.262.489 1.694.625.712.227 1.36.195 1.871.118.571-.085 1.758-.719 2.006-1.413.248-.694.248-1.289.173-1.413-.074-.124-.272-.198-.57-.347m-5.421 7.403h-.004a9.87 9.87 0 01-5.031-1.378l-.361-.214-3.741.982.998-3.648-.235-.374a9.86 9.86 0 01-1.51-5.26c.001-5.45 4.436-9.884 9.888-9.884 2.64 0 5.122 1.03 6.988 2.898a9.825 9.825 0 012.893 6.994c-.003 5.45-4.437 9.884-9.885 9.884m8.413-18.297A11.815 11.815 0 0012.05 0C5.495 0 .16 5.335.157 11.892c0 2.096.547 4.142 1.588 5.945L.057 24l6.305-1.654a11.882 11.882 0 005.683 1.448h.005c6.554 0 11.89-5.335 11.893-11.893c0-3.18-1.24-6.179-3.495-8.428"/>
            </svg>
        </div>
    </form>
    <script src="../Scripts/JavaScript.js"></script>
</body>
</html>