const en = {
  'common.name': 'Name',
  'common.cancel': 'Cancel',
  'common.save': 'Save',
  'common.edit': 'Edit',
  'common.delete': 'Delete',
  'common.deleteWarning': 'This action cannot be undone.',
  'common.deleteConfirm': 'Yes, delete',
  'common.errorLength': 'Must be between {min} and {max} characters long.',
  'specialties.title': 'Specialties',
  'specialties.desc': 'The medical areas you can assign to each doctor.',
  'specialties.add': 'New specialty',
  'specialties.create': 'Create specialty',
  'specialties.createPlaceholder': 'E.g. Ophthalmology',
  'specialties.edit': 'Edit name',
  'specialties.deleteTitle': 'Delete {name}?',
  'specialties.searchPlaceholder': 'Search by name',
  'specialties.loading': 'Loading specialties...',
  'specialties.searchNoMatch': 'No specialties matching "{text}" were found',
  'specialties.listEmpty': 'There are no specialties yet',
  'doctors.title': 'Doctors',
};

export type TranslationKey = keyof typeof en;

const es: Record<TranslationKey, string> = {
  'common.name': 'Nombre',
  'common.cancel': 'Cancelar',
  'common.save': 'Guardar',
  'common.edit': 'Editar',
  'common.delete': 'Borrar',
  'common.deleteWarning': 'Esta acción no se puede deshacer.',
  'common.deleteConfirm': 'Sí, borrar',
  'common.errorLength': 'Debe tener entre {min} y {max} caracteres.',
  'specialties.title': 'Especialidades',
  'specialties.desc': 'Las áreas médicas que puedes asignar a cada médico.',
  'specialties.add': 'Nueva especialidad',
  'specialties.edit': 'Editar nombre',
  'specialties.create': 'Crear especialidad',
  'specialties.createPlaceholder': 'Ej. Oftalmología',
  'specialties.deleteTitle': '¿Borrar {name}?',
  'specialties.searchPlaceholder': 'Buscar por nombre',
  'specialties.loading': 'Cargando especialidades...',
  'specialties.searchNoMatch': 'No se encontraron especialidades que coincidan con "{text}"',
  'specialties.listEmpty': 'Aún no hay especialidades',
  'doctors.title': 'Médicos',
};

export const translations = { en, es };
export type Language = keyof typeof translations;
